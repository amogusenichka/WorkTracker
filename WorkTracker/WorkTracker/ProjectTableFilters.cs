using System.Data;

namespace WorkTracker;

internal sealed class ProjectTableFilters : IDisposable
{
    private sealed record FilterOption(string Text, object? Value)
    {
        public override string ToString() => Text;
    }

    private readonly ProjectTableController _controller;
    private readonly ComboBox _numberFilter;
    private readonly ComboBox _employeeFilter;
    private readonly ComboBox _roleFilter;
    private readonly ComboBox _statusFilter;
    private readonly DateTimePicker _dateFilter;
    private readonly CheckBox _dateFilterEnabled;
    private bool _refreshingOptions;

    public ProjectTableFilters(
        ProjectTableController controller,
        ComboBox numberFilter,
        ComboBox employeeFilter,
        ComboBox roleFilter,
        ComboBox statusFilter,
        DateTimePicker dateFilter,
        CheckBox dateFilterEnabled)
    {
        _controller = controller;
        _numberFilter = numberFilter;
        _employeeFilter = employeeFilter;
        _roleFilter = roleFilter;
        _statusFilter = statusFilter;
        _dateFilter = dateFilter;
        _dateFilterEnabled = dateFilterEnabled;

        foreach (var combo in new[] { _numberFilter, _employeeFilter, _roleFilter, _statusFilter })
            combo.DropDownStyle = ComboBoxStyle.DropDownList;

        _numberFilter.SelectedIndexChanged += OnFilterChanged;
        _employeeFilter.SelectedIndexChanged += OnFilterChanged;
        _roleFilter.SelectedIndexChanged += OnFilterChanged;
        _statusFilter.SelectedIndexChanged += OnFilterChanged;
        _dateFilter.ValueChanged += OnFilterChanged;
        _dateFilterEnabled.CheckedChanged += OnFilterChanged;
        _controller.RowsChanged += OnRowsChanged;

        RefreshOptions();
    }

    private void OnRowsChanged(object? sender, EventArgs e) => RefreshOptions();

    private void OnFilterChanged(object? sender, EventArgs e)
    {
        if (!_refreshingOptions)
            Apply();
    }

    private void RefreshOptions()
    {
        var rows = _controller.FilterRows;
        SetOptions(_numberFilter,
            rows.Select(row => AsText(row["number"]))
                .Where(number => number.Length > 0 && !number.Contains('.'))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(number => number, StringComparer.OrdinalIgnoreCase));
        SetOptions(_employeeFilter,
            rows.Where(row => AsText(row["number"]).Contains('.'))
                .Select(row => AsText(row["login"]))
                .Where(value => value.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(value => value, StringComparer.OrdinalIgnoreCase));
        SetOptions(_roleFilter,
            rows.Where(row => AsText(row["number"]).Contains('.'))
                .Select(row => AsText(row["role"]))
                .Where(value => value.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(value => value, StringComparer.OrdinalIgnoreCase));

        var oldStatus = SelectedValue(_statusFilter);
        _refreshingOptions = true;
        try
        {
            _statusFilter.BeginUpdate();
            _statusFilter.Items.Clear();
            _statusFilter.Items.Add(new FilterOption(string.Empty, null));
            foreach (var (id, text) in _controller.StatusFilterOptions)
                _statusFilter.Items.Add(new FilterOption(text, id));
            SelectOption(_statusFilter, oldStatus);
        }
        finally
        {
            _statusFilter.EndUpdate();
            _refreshingOptions = false;
        }

        Apply();
    }

    private void SetOptions(ComboBox combo, IEnumerable<string> values)
    {
        var oldValue = SelectedValue(combo) as string;
        _refreshingOptions = true;
        try
        {
            combo.BeginUpdate();
            combo.Items.Clear();
            combo.Items.Add(new FilterOption(string.Empty, null));
            foreach (var value in values)
                combo.Items.Add(new FilterOption(value, value));
            SelectOption(combo, oldValue);
        }
        finally
        {
            combo.EndUpdate();
            _refreshingOptions = false;
        }
    }

    private static object? SelectedValue(ComboBox combo) =>
        (combo.SelectedItem as FilterOption)?.Value;

    private static void SelectOption(ComboBox combo, object? value)
    {
        for (int index = 0; index < combo.Items.Count; index++)
        {
            if (combo.Items[index] is FilterOption option && Equals(option.Value, value))
            {
                combo.SelectedIndex = index;
                return;
            }
        }
        combo.SelectedIndex = 0;
    }

    private void Apply()
    {
        string? number = SelectedValue(_numberFilter) as string;
        string? employee = SelectedValue(_employeeFilter) as string;
        string? role = SelectedValue(_roleFilter) as string;
        int? status = SelectedValue(_statusFilter) is int selectedStatus ? selectedStatus : null;
        bool useDate = _dateFilterEnabled.Checked;
        DateTime date = _dateFilter.Value.Date;

        var rows = _controller.FilterRows;
        var childrenByParent = rows
            .Where(row => IsSubtask(AsText(row["number"])))
            .GroupBy(row => ParentNumber(AsText(row["number"])), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.OrdinalIgnoreCase);

        _controller.ApplyRowFilter(row =>
        {
            string rowNumber = AsText(row["number"]);
            bool isSubtask = IsSubtask(rowNumber);

            if (number is not null)
            {
                string targetNumber = isSubtask ? ParentNumber(rowNumber) : rowNumber;
                if (!string.Equals(targetNumber, number, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            if (employee is not null || role is not null)
            {
                bool MatchesPerson(DataRow candidate) =>
                    (employee is null || string.Equals(AsText(candidate["login"]), employee, StringComparison.OrdinalIgnoreCase))
                    && (role is null || string.Equals(AsText(candidate["role"]), role, StringComparison.OrdinalIgnoreCase));

                bool matches = isSubtask
                    ? MatchesPerson(row)
                    : childrenByParent.TryGetValue(rowNumber, out var children) && children.Any(MatchesPerson);
                if (!matches)
                    return false;
            }

            if (status is int requiredStatus
                && (row["status"] is not int rowStatus || rowStatus != requiredStatus))
                return false;

            if (useDate
                && (row["plan_start"] is not DateTime start
                    || row["plan_end"] is not DateTime end
                    || date < start.Date
                    || date > end.Date))
                return false;

            return true;
        });
    }

    private static string AsText(object value) => value is string text ? text : string.Empty;

    private static bool IsSubtask(string number) => number.Contains('.');

    private static string ParentNumber(string number)
    {
        int separator = number.IndexOf('.');
        return separator < 0 ? number : number[..separator];
    }

    public void Dispose()
    {
        _numberFilter.SelectedIndexChanged -= OnFilterChanged;
        _employeeFilter.SelectedIndexChanged -= OnFilterChanged;
        _roleFilter.SelectedIndexChanged -= OnFilterChanged;
        _statusFilter.SelectedIndexChanged -= OnFilterChanged;
        _dateFilter.ValueChanged -= OnFilterChanged;
        _dateFilterEnabled.CheckedChanged -= OnFilterChanged;
        _controller.RowsChanged -= OnRowsChanged;
        _controller.ApplyRowFilter(null);
    }
}
