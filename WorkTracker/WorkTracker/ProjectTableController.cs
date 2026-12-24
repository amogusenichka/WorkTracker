using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using WorkTracker.Data;
using WorkTracker.UI;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using System.Drawing.Drawing2D;
using System.Formats.Nrbf;
using System.Collections;

namespace WorkTracker;

internal sealed record StatusItem(int Id, string Text);

public sealed class ProjectTableController
{
    //довідники
    private static readonly StatusItem[] Statuses =
    {
        new(1, "Очікує"), new(2, "У процесі"), new(3, "Завершено")
    };
    private static readonly (string Column, string Field)[] Map =
    {
        ("TaskNumber", "number"),
        ("TaskName", "name"),
        ("TaskEmployee", "login"),
        ("TaskRole", "role"),
        ("TaskPlanStart", "plan_start"),
        ("TaskPlanEnd", "plan_end"),
        ("TaskFactStart", "fact_start"),
        ("TaskFactEnd", "fact_end"),
        ("TaskStatus", "status"),
        ("TaskPercentage", "percent"),
        ("TaskCheck", "chk")
    };

    private static readonly string[] RequiredColumns =
    {
        "id", "rv", "sort_key", "number", "name", "login", "role", "plan_start", "plan_end", "fact_start", "fact_end", "status", "percent", "chk", "filter_visible"
    };

    //поля, які відправляютьcя на сервер
    private static readonly string[] SubtaskPersisted = { "number", "name", "login", "plan_start", "plan_end", "status" };
    private static readonly string[] TaskPersisted = { "number", "name", "plan_start", "plan_end" };

    private static readonly Dictionary<string, string> FieldTitles = new()
    {
        ["number"] = "номер",
        ["name"] = "назва",
        ["login"] = "виконавець",
        ["plan_start"] = "початок за планом",
        ["plan_end"] = "кінець за планом",
        ["status"] = "статус"
    };

    private const string DateFormat = "dd.MM.yyyy";
    private static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("uk-UA");
    private static readonly Regex NumberRx = new(@"^\d{1,5}(\.\d{1,5})?$", RegexOptions.Compiled);

    private static readonly Color TaskBack = Color.FromArgb(238, 240, 245);
    private static readonly Color Early = Color.FromArgb(198, 239, 206); //раніше плану
    private static readonly Color Late = Color.FromArgb(255, 199, 206); //пізніше плану
    private static readonly Color Missing = Color.FromArgb(255, 235, 200); //обов'язкове поле не заповнено

    //стан
    private readonly DataGridView _grid;
    private readonly Form _owner;
    private readonly DataTable _table = NewTable();
    private readonly DataView _view;
    private readonly BindingSource _binding = new();
    private readonly Dictionary<string, string> _fieldByColumn;
    private readonly Dictionary<string, string> _roleByLogin = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _sessionLog = new(); //що вже було збережено під час змін
    private readonly Font _boldFont;

    private ProjectInfo? _project;
    private bool _editMode, _loading, _inRecalc, _recalcQueued, _busy, _lastDirty;
    private int _lastChangeCount;
    private string? _numberBeforeEdit;

    public event EventHandler? DirtyChanged;
    public event EventHandler? RowsChanged;
    public event Action<string>? Status;
    public event EventHandler? SessionExpired;

    //створення
    public ProjectTableController(DataGridView grid, Form owner)
    {
        _grid = grid;
        _owner = owner;
        _fieldByColumn = Map.ToDictionary(map => map.Column, map => map.Field);
        _boldFont = new Font(grid.Font, FontStyle.Bold);

        foreach (var (column, _) in Map)
            if (grid.Columns[column] is null)
                throw new InvalidOperationException($"У таблицы {grid.Name} немає колонки {column}.");
        if (grid.Columns["TaskRole"] is not DataGridViewTextBoxColumn)
            throw new InvalidOperationException("TaskRole має бути TextBoxColumn.");
        if (grid.Columns["TaskStatus"] is not DataGridViewComboBoxColumn statusColumn)
            throw new InvalidOperationException("TaskStatus має бути ComboBoxColumn.");


        foreach (var required in RequiredColumns)
            if (!_table.Columns.Contains(required))
                throw new InvalidOperationException($"У таблиці не має колонки {required}. Перевір NewTable() і що _table не підмінюється іншою таблицею.");
        _view = new DataView(_table) { Sort = "sort_key", RowFilter = "[filter_visible] = true" }; //можливо потім зміню
        _binding.DataSource = _view;

        grid.AutoGenerateColumns = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;

        foreach (var (column, field) in Map) grid.Columns[column].DataPropertyName = field;
        foreach (DataGridViewColumn col in grid.Columns) col.SortMode = DataGridViewColumnSortMode.NotSortable; //Тут використовується sort_key

        statusColumn.DataSource = Statuses;
        statusColumn.ValueMember = nameof(StatusItem.Id);
        statusColumn.DisplayMember = nameof(StatusItem.Text);

        foreach (var name in new[] { "TaskPlanStart", "TaskPlanEnd", "TaskFactStart", "TaskFactEnd" })
        {
            var style = grid.Columns[name].DefaultCellStyle;
            style.Format = DateFormat;
            style.FormatProvider = Uk; //вхід та вихід завжди дд.мм.гггг
            style.NullValue = string.Empty;
            style.DataSourceNullValue = DBNull.Value;
        }
        foreach (var name in new[] { "TaskRole", "TaskFactStart", "TaskFactEnd", "TaskPercentage" })
            grid.Columns[name].ReadOnly = true;

        grid.DataSource = _binding;
        HookEvents();
    }

    private void HookEvents()
    {
        _grid.CellBeginEdit += OnCellBeginEdit;
        _grid.CellValidating += OnCellValidating;
        _grid.CellEndEdit += OnCellEndEdit;
        _grid.RowValidating += OnRowValidating;
        _grid.RowValidated += (_, _) => QueueRecalc();
        _grid.CellFormatting += OnCellFormatting;
        _grid.CellToolTipTextNeeded += OnToolTip;
        _grid.DataError += OnDataError;
        _grid.EditingControlShowing += OnEditingControlShowing;
        _grid.UserDeletingRow += OnUserDeletingRow;
        _grid.CurrentCellDirtyStateChanged += OnDirtyState;
        _grid.CellValueChanged += OnCellValueChanged;

        _table.ColumnChanged += (_, evt) =>
        {
            if (_loading || _inRecalc) return;
            if (evt.Column.ColumnName is "number" or "name" or "login" or "status" or "plan_start" or "plan_end")
                QueueRecalc();
        };
        _table.RowDeleted += (_, _) => { if (!_loading && !_inRecalc) QueueRecalc(); };
        _table.RowChanged += (_, evt) =>
        {
            if (!_loading && !_inRecalc && evt.Action == DataRowAction.Add) QueueRecalc();
        };
    }

    private static DataTable NewTable()
    {
        var table = new DataTable("work");
        table.Columns.Add("id", typeof(int)); //пустує у нових строках, відповідає work_item_id 
        table.Columns.Add("rv", typeof(byte[])); //row_version
        table.Columns.Add(new DataColumn("sort_key", typeof(long)) { DefaultValue = long.MaxValue });
        table.Columns.Add("number", typeof(string));
        table.Columns.Add("name", typeof(string));
        table.Columns.Add("login", typeof(string));
        table.Columns.Add("role", typeof(string));
        table.Columns.Add("plan_start", typeof(DateTime));
        table.Columns.Add("plan_end", typeof(DateTime));
        table.Columns.Add("fact_start", typeof(DateTime));
        table.Columns.Add("fact_end", typeof(DateTime));
        table.Columns.Add("status", typeof(int));
        table.Columns.Add("percent", typeof(string));
        table.Columns.Add(new DataColumn("chk", typeof(bool)) { DefaultValue = false });
        table.Columns.Add(new DataColumn("filter_visible", typeof(bool)) { DefaultValue = true });
        return table;
    }

    //публічний API
    public bool CanEditStructure => DbSession.AccessLevel >= 3 && _project is { IsSecure: false };

    public bool EditMode
    {
        get => _editMode;
        set
        {
            if (value && !CanEditStructure)
            {
                if (DbSession.AccessLevel >= 3) Notify.Show(_owner, Messages.ProjectSecure);
                else Status?.Invoke("ERR-203: Недостатньо прав для цієї дії.");
                value = false;
            }
            _editMode = value;
            ApplyEditMode();
        }
    }

    private void ApplyEditMode()
    {
        bool on = _editMode && CanEditStructure;
        _grid.AllowUserToAddRows = on;
        _grid.AllowUserToDeleteRows = on;
    }

    public bool HasChanges => _table.Rows.Cast<DataRow>().Any(row =>
    row.RowState == DataRowState.Deleted ? row["id", DataRowVersion.Original] is int : IsDirty(row));

    public int UnsavedCellChangeCount => _table.Rows.Cast<DataRow>().Sum(CountChangedCells);

    public bool HasCompletelyEmptyRows => Live().Any(IsCompletelyEmptyRow);

    internal IReadOnlyList<DataRow> FilterRows => Live().ToList();

    internal IReadOnlyList<(int Id, string Text)> StatusFilterOptions =>
        Statuses.Select(status => (status.Id, status.Text)).ToList();

    internal void ApplyRowFilter(Func<DataRow, bool>? predicate)
    {
        foreach (var row in Live())
            row["filter_visible"] = predicate?.Invoke(row) ?? true;
    }

    public void Clear()
    {
        _loading = true;
        try { _table.Clear(); }
        finally { _loading = false; }
        _project = null;
        _sessionLog.Clear();
        _editMode = false;
        ApplyEditMode();
        UpdateDirty();
        RowsChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task LoadAsync(ProjectInfo project)
    {
        _project = project;
        var itemsTask = DbApi.GetWorkItemsAsync(project.ProjectId);
        var membersTask = DbApi.GetProjectMembersAsync(project.ProjectId);
        try
        {
            await Task.WhenAll(itemsTask, membersTask);
        }
        catch (Exception ex)
        {
            if (!_owner.IsDisposed) Notify.ShowException(_owner, ex);
            return;
        }
        if (_owner.IsDisposed) return;

        FillMembers(membersTask.Result);

        _loading = true;
        try
        {
            _table.Clear();
            foreach (DataRow subt in itemsTask.Result.Rows)
            {
                bool sub = subt["parent_order"] is not DBNull; //послідовність значень = послідовність колонок у NewTable()
                _table.LoadDataRow(new object[]
                {
                    subt["work_item_id"], subt["row_version"], long.MaxValue, NumberOf(subt), subt["name"], subt["employee_login"],
                    string.Empty, subt["planned_start"], subt["planned_end"], subt["actual_start"], subt["actual_end"],
                    sub ? Convert.ToInt32(subt["status_id"]) : 1, string.Empty, false, true
                }, true);
            }
        }
        finally { _loading = false; }

        Recalc(force: true);
        _table.AcceptChanges();
        _sessionLog.Clear();
        _editMode = false;
        ApplyEditMode();
        UpdateDirty();
        Status?.Invoke($"Завантажено {_table.Rows.Count} робіт.");
    }

    public async Task ReloadAsync()
    {
        if (_project is null) return;
        if (HasChanges && MessageBox.Show(_owner, "Незбережені зміни буде втрачено. Оновити таблицю?",
            "Оновлення...", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        await LoadAsync(_project);
    }

    private void FillMembers(DataTable members)
    {
        bool uk = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "uk";
        _roleByLogin.Clear();
        foreach (DataRow mbr in members.Rows)
            _roleByLogin[(string)mbr["login"]] = (string)(uk ? mbr["business_role_uk"] : mbr["business_role_en"]);

        var column = (DataGridViewComboBoxColumn)_grid.Columns["TaskEmployee"]!;
        column.DataSource = new DataView(members) { Sort = "login" };
        column.DisplayMember = "login";
        column.ValueMember = "login";
    }

    //збереження 
    public async Task<bool> SaveAsync(bool silent)
    {
        if (_busy || _project is null) return true;
        if (silent && (_grid.IsCurrentCellInEditMode || _grid.IsCurrentRowDirty)) return true; // користувач заповнює запис у цей момент

        if (!silent)
        {
            if (!_grid.EndEdit()) return false;
            _binding.EndEdit();
        }

        var payload = BuildPayload();
        if (!silent && HasChanges)
        {
            using var summary = new ChangeSummaryForm(BuildChangesText(payload, includeSessionLog: false));
            summary.ShowDialog(_owner);
        }

        if (payload.Items.Rows.Count == 0 && payload.DeletedIds.Count == 0)
        {
            if (!silent)
                Status?.Invoke(payload.Skipped > 0
                    ? $"Немає готових до збереження рядків. {payload.Skipped} неповних." : "Немає змін.");
            return true;
        }

        _busy = true;
        bool wasReadOnly = _grid.ReadOnly;
        _grid.ReadOnly = true; //поки відбувається збереження - неможливо оновити щось у таблиці
        try
        {
            var server = await DbApi.SaveWorkItemsAsync(_project.ProjectId, payload.Items, payload.DeletedIds);
            if (_owner.IsDisposed)
                return false;

            _sessionLog.AddRange(payload.Log);
            Merge(server, payload);

            int sent = payload.Items.Rows.Count + payload.DeletedIds.Count;
            Status?.Invoke($"{(silent ? "Автозбережено" : "Збережено")} {DateTime.Now:HH:mm}: {sent}" + (payload.Skipped > 0 ? $", {payload.Skipped} неповних пропущено." : string.Empty));
            return true;
        }

        catch (Exception ex)
        {
            if (_owner.IsDisposed)
                return false;
            if (ex is SqlException { Number: 50002 }) SessionExpired?.Invoke(this, EventArgs.Empty);

            if (silent)
            {
                var message = Messages.FromException(ex);
                Status?.Invoke($"Автозбереження не вдалося через помилку {message.Code}.");
            }
            else Notify.ShowException(_owner, ex);
            return false;
        }
        finally
        {
            _grid.ReadOnly = wasReadOnly;
            _busy = false;
        }
    }

    public async Task<bool> FinishEditingAsync()
    {
        if (_busy)
        {
            Status?.Invoke("Дочекайтеся завершення збереження.");
            return false;
        }
        if (_project is null)
        {
            EditMode = false;
            return true;
        }
        if (!_grid.EndEdit()) return false;
        _binding.EndEdit();

        if (!HasChanges)
        {
            _sessionLog.Clear();
            EditMode = false;
            return true;
        }

        var payload = BuildPayload();
        using var dialog = new ChangeSummaryForm(BuildChangesText(payload, includeSessionLog: true), allowExitChoices: true);
        switch (dialog.ShowDialog(_owner))
        {
            case DialogResult.Yes:
                if (!await SaveAsync(silent: false) || HasCompletelyEmptyRows) return false;
                break;
            case DialogResult.No:
                _table.RejectChanges();
                Recalc(force: true);
                break;
            default:
                return false;
        }

        _sessionLog.Clear();
        EditMode = false;
        return true;
    }

    private string BuildChangesText(Payload payload, bool includeSessionLog)
    {
        var text = new StringBuilder();
        if (includeSessionLog && _sessionLog.Count > 0)
        {
            text.AppendLine("Вже збережено:");
            foreach (var line in _sessionLog) text.AppendLine(" " + line);
            text.AppendLine("Ці зміни вже збережені на сервері та не будуть скинуті.");
            text.AppendLine();
        }

        var changes = new List<string>();
        if (payload.SentRows.Count > 0 || payload.DeletedRows.Count > 0)
            changes.Add("Можна зберегти:");
        changes.AddRange(payload.SentRows.Select(DescribeChanged));
        changes.AddRange(payload.DeletedRows.Select(row =>
            $"- {row["number", DataRowVersion.Original]} {row["name", DataRowVersion.Original]}"));
        if (payload.UnsendableRows.Count > 0)
        {
            changes.Add("Не можна зберегти — перевірте незаповнені або некоректні значення:");
            changes.AddRange(payload.UnsendableRows.Select(item => $"{DescribeChanged(item.Row)} — {item.Reason}"));
        }
        if (changes.Count > 0)
        {
            text.AppendLine("Несохранённые изменения:");
            foreach (var change in changes) text.AppendLine(" " + change);
            text.AppendLine();
        }
        if (payload.Skipped > 0)
            text.AppendLine($"{payload.Skipped} неполных строк не будут сохранены, пока обязательные поля не заполнены.");
        return text.ToString();
    }

    private sealed class Payload
    {
        public DataTable Items = NewItemsTable();
        public readonly List<int> DeletedIds = new();
        public readonly List<DataRow> SentRows = new();
        public readonly List<DataRow> DeletedRows = new();
        public readonly List<(DataRow Row, string Reason)> UnsendableRows = new();
        public readonly List<string> Log = new();
        public int Skipped;
    }

    private static DataTable NewItemsTable()
    {
        var table = new DataTable();
        table.Columns.Add("id", typeof(int));
        table.Columns.Add("rv", typeof(byte[]));
        table.Columns.Add("parent_order", typeof(int));
        table.Columns.Add("order_no", typeof(int));
        table.Columns.Add("name", typeof(string));
        table.Columns.Add("employee_login", typeof(string));
        table.Columns.Add("planned_start", typeof(DateTime));
        table.Columns.Add("planned_end", typeof(DateTime));
        table.Columns.Add("status_id", typeof(byte));
        return table;
    }
    //на сервер надсилаються тільки повністю заповнені строки.
    //підзадача надсилається тільки якщо її задача вже є на сервер без змін або надсилається разом
    private Payload BuildPayload()
    {
        var payload = new Payload();
        var live = Live().ToList();
        var dirty = Live().Where(IsDirty).ToList();

        var sendableTaskNumbers = dirty.Where(row => IsTask(row) && IsComplete(row)).Select(row => Str(row, "number")).ToHashSet();
        var cleanSavedTaskNumbers = live.Where(row => IsTask(row) && row["id"] is int && !IsDirty(row)).Select(row => Str(row, "number")).ToHashSet();

        foreach (var row in dirty)
        {
            bool ready = IsComplete(row);
            if (ready && IsSubtask(row))
            {
                string parent = Str(row, "number").Split('.')[0];
                ready = sendableTaskNumbers.Contains(parent) || cleanSavedTaskNumbers.Contains(parent);
            }

            if (!ready)
            {
                payload.Skipped++;
                payload.UnsendableRows.Add((row, GetSaveBlockReason(row, sendableTaskNumbers, cleanSavedTaskNumbers)));
                continue;
            }
            AddItem(payload, row);
            payload.SentRows.Add(row);
            payload.Log.Add(DescribeChanged(row));
        }

        foreach (var row in _table.Rows.Cast<DataRow>().Where(x => x.RowState == DataRowState.Deleted))
        {
            if (row["id", DataRowVersion.Original] is not int id) continue;
            payload.DeletedIds.Add(id);
            payload.DeletedRows.Add(row);
            payload.Log.Add($"- {row["number", DataRowVersion.Original]} {row["name", DataRowVersion.Original]}");
        }
        return payload;
    }

    private static void AddItem(Payload payload, DataRow row)
    {
        TryParseNumber(Str(row, "number"), out int major, out int? minor, out _);
        bool sub = minor is not null;

        payload.Items.Rows.Add(
            row["id"],
            row["rv"],
            sub ? (object)major : DBNull.Value,
            sub ? minor!.Value : major,
            Str(row, "name").Trim(),
            sub ? Str(row, "login") : DBNull.Value,
            ((DateTime)row["plan_start"]).Date,
            ((DateTime)row["plan_end"]).Date,
            sub ? (object)(byte)StatusOf(row) : DBNull.Value);
    }

    private static string DescribeChanged(DataRow row)
    {
        string num = Str(row, "number"),
            name = Str(row, "name");
        if (row.RowState == DataRowState.Added)
            return $"+ {num} {name}";

        var cols = IsSubtask(row) ? SubtaskPersisted : TaskPersisted;
        var changed = cols
            .Where(col => !Equals(row[col, DataRowVersion.Original], row[col, DataRowVersion.Current]))
            .Select(col => FieldTitles[col]);
        return $"- {num} {name} ({string.Join(", ", changed)})";
    }

    //відповідь сервера, тобто нові ідентифікаторі та версії, перераховані дати задач.
    //видалені строки прибираються
    private void Merge(DataTable server, Payload payload)
    {
        var byId = server.Rows.Cast<DataRow>().ToDictionary(row => Convert.ToInt32(row["work_item_id"]));
        var byNumber = server.Rows.Cast<DataRow>().ToDictionary(NumberOf);

        _inRecalc = true;
        try
        {
            foreach (var row in payload.DeletedRows) row.AcceptChanges();

            foreach (var row in payload.SentRows)
            {
                DataRow? svr = row["id"] is int id ? byId.GetValueOrDefault(id) : byNumber.GetValueOrDefault(Str(row, "number"));
                if (svr is null) continue;
                Apply(row, svr);
                row.AcceptChanges();
            }

            //інші чисті записи будуть оновлені

            foreach (var row in Live().Where(x => !payload.SentRows.Contains(x)
            && !IsDirty(x)
            && x["id"] is int).ToList())
            {
                if (byId.TryGetValue((int)row["id"], out var svr))
                {
                    Apply(row, svr);
                    row.AcceptChanges();
                }
            }
        }
        finally { _inRecalc = false; }

        QueueRecalc();
    }

    private static void Apply(DataRow row, DataRow svr)
    {
        row["id"] = svr["work_item_id"];
        row["rv"] = svr["row_version"];
        row["name"] = svr["name"];
        row["plan_start"] = svr["planned_start"];
        row["plan_end"] = svr["planned_end"];
        row["fact_start"] = svr["actual_start"];
        row["fact_end"] = svr["actual_end"];
        if (svr["parent_order"] is not DBNull)
        {
            row["login"] = svr["employee_login"];
            row["status"] = Convert.ToInt32(svr["status_id"]);
        }
    }


    private static string NumberOf(DataRow subt) =>
        subt["parent_order"] is DBNull
        ? Convert.ToInt32(subt["order_no"]).ToString(CultureInfo.InvariantCulture)
        : $"{Convert.ToInt32(subt["parent_order"])}.{Convert.ToInt32(subt["order_no"])}";

    //класифікація строк
    private IEnumerable<DataRow> Live() =>
        _table.Rows.Cast<DataRow>().Where(row => row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached);

    private static string Str(DataRow row, string col) => row[col] as string ?? string.Empty;
    private static bool IsNull(DataRow row, string col) =>
        row[col] is DBNull || (row[col] is string str && string.IsNullOrEmpty(str));
    private static int StatusOf(DataRow row) => row["status"] is int str ? str : 1;
    private static bool IsSubtask(DataRow row) => Str(row, "number").Contains('.');
    private static bool IsTask(DataRow row)
    {
        var num = Str(row, "number");
        return num.Length > 0 && !num.Contains('.');
    }

    private List<DataRow> Children(DataRow task)
    {
        string prefix = Str(task, "number") + ".";
        return Live().Where(row => IsSubtask(row) && Str(row, "number").StartsWith(prefix, StringComparison.Ordinal)).ToList();
    }

    private DataRow? ParentOf(DataRow sub)
    {
        string parent = Str(sub, "number").Split('.')[0];
        return Live().FirstOrDefault(row => IsTask(row) && Str(row, "number") == parent);
    }

    private static bool TryParseNumber(string? str, out int major, out int? minor, out string normalized)
    {
        major = 0;
        minor = null;
        normalized = string.Empty;
        str = str?.Trim();
        if (string.IsNullOrEmpty(str) || !NumberRx.IsMatch(str)) return false;

        var parts = str.Split('.');
        major = int.Parse(parts[0], CultureInfo.InvariantCulture);
        if (parts.Length > 1) minor = int.Parse(parts[1], CultureInfo.InvariantCulture);
        if (major < 1 || (minor is not null && minor < 1)) return false;

        normalized = minor is null ? major.ToString(CultureInfo.InvariantCulture)
            : $"{major}.{minor.Value}";
        return true;
    }

    //зміни рахуються тільки за полями, які надсилаються на сервер
    private static bool IsDirty(DataRow row)
    {
        if (row.RowState == DataRowState.Added) return true;
        if (row.RowState != DataRowState.Modified) return false;

        var cols = IsSubtask(row) ? SubtaskPersisted : TaskPersisted;
        return cols.Any(col => !Equals(row[col, DataRowVersion.Original], row[col, DataRowVersion.Current]));
    }

    private static bool IsCompletelyEmptyRow(DataRow row) =>
        new[] { "number", "name", "login", "plan_start", "plan_end" }
            .All(column => row[column] is DBNull || row[column] is string value && string.IsNullOrWhiteSpace(value));

    private void CloseEditModeWhenNoEmptyRows()
    {
        if (EditMode && !HasCompletelyEmptyRows)
            EditMode = false;
    }

    private static int CountChangedCells(DataRow row)
    {
        var columns = row.RowState == DataRowState.Deleted
            ? (row["number", DataRowVersion.Original] as string)?.Contains('.') == true ? SubtaskPersisted : TaskPersisted
            : IsSubtask(row) ? SubtaskPersisted : TaskPersisted;

        if (row.RowState == DataRowState.Deleted)
            return columns.Count(column => row[column, DataRowVersion.Original] is not DBNull
                && row[column, DataRowVersion.Original] is not string { Length: 0 });
        if (row.RowState == DataRowState.Added)
            return columns.Count(column => row[column] is not DBNull
                && row[column] is not string { Length: 0 });
        if (row.RowState != DataRowState.Modified)
            return 0;

        return columns.Count(column => !Equals(row[column, DataRowVersion.Original], row[column, DataRowVersion.Current]));
    }

    private string GetSaveBlockReason(DataRow row, HashSet<string> sendableTaskNumbers, HashSet<string> cleanSavedTaskNumbers)
    {
        var missing = new List<string>();
        if (!TryParseNumber(Str(row, "number"), out _, out _, out _)) missing.Add("номер");
        if (IsNull(row, "name")) missing.Add("назва");
        if (IsNull(row, "plan_start")) missing.Add("дата початку");
        if (IsNull(row, "plan_end")) missing.Add("дата завершення");
        if (row["plan_start"] is DateTime start && row["plan_end"] is DateTime end && end < start)
            missing.Add("дата завершення раніше дати початку");
        if (IsSubtask(row) && (IsNull(row, "login") || !_roleByLogin.ContainsKey(Str(row, "login"))))
            missing.Add("виконавець");
        if (missing.Count > 0) return "не заповнено або некоректно: " + string.Join(", ", missing);

        if (IsSubtask(row))
        {
            string parent = Str(row, "number").Split('.')[0];
            if (!sendableTaskNumbers.Contains(parent) && !cleanSavedTaskNumbers.Contains(parent))
                return "батьківська задача відсутня, не заповнена або не збережена";
        }
        return "перевірте обов'язкові значення";
    }

    private bool IsComplete(DataRow row)
    {
        if (!TryParseNumber(Str(row, "number"), out _, out _, out _)) return false;
        if (IsNull(row, "name") || IsNull(row, "plan_start") || IsNull(row, "plan_end")) return false;
        if ((DateTime)row["plan_end"] < (DateTime)row["plan_start"]) return false;
        if (IsSubtask(row)
            && (IsNull(row, "login") || IsNull(row, "role") || !_roleByLogin.ContainsKey(Str(row, "login")))) return false;
        return true;
    }

    private static void Set(DataRow row, string col, object? value)
    {
        object val = value ?? DBNull.Value;
        if (!Equals(row[col], val)) row[col] = val;
    }
    //порядок сортування, ролей, фактичних дат підзадач за статусом, статус, процентний показник та дати задач
    //не виконується, поки користувач змінює клітинку або строку, оскільки перестановка строк блокувала б введення
    private void Recalc(bool force = false)
    {
        if (_inRecalc || _loading) return;
        if (!force && (_grid.IsCurrentCellInEditMode || _grid.IsCurrentRowDirty)) return;

        _inRecalc = true;
        try
        {
            var live = Live().ToList();

            foreach (var row in live)
            {
                Set(row, "sort_key", TryParseNumber(Str(row, "number"), out int a, out int? b, out _)
                    ? (long)a * 100000 + (b ?? 0) : long.MaxValue);
                Set(row, "role", _roleByLogin.TryGetValue(Str(row, "login"), out var role) ? role : string.Empty);

                if (row.RowState == DataRowState.Added && !IsComplete(row))
                    Set(row, "status", null);
                else if (IsSubtask(row) && IsComplete(row) && IsNull(row, "status"))
                    Set(row, "status", 1);

                if (IsSubtask(row) && row["status"] is int) ApplyFactRules(row);
            }

            var groupedByTask = live.Where(IsSubtask)
                .GroupBy(row => Str(row, "number").Split('.')[0])
                .ToDictionary(gr => gr.Key, gr => gr.ToList());

            foreach (var task in live.Where(IsTask))
            {
                var child = groupedByTask.GetValueOrDefault(Str(task, "number")) ?? new List<DataRow>();
                int total = child.Count;
                int done = child.Count(chd => StatusOf(chd) == 3);
                int waiting = child.Count(chd => StatusOf(chd) == 1);

                Set(task, "login", null);               //у задачі немає виконавця
                Set(task, "role", string.Empty);
                Set(task, "status", IsComplete(task) ? total == 0 ? 1 : done == total ? 3 : waiting == total ? 1 : 2 : null);
                Set(task, "percent", total == 0 ? string.Empty : $"{100 * done / total} %");

                var starts = child.Where(chd => chd["fact_start"] is DateTime).Select(chd => (DateTime)chd["fact_start"]).ToList();
                var ends = child.Where(chd => chd["fact_end"] is DateTime).Select(chd => (DateTime)chd["fact_end"]).ToList();
                Set(task, "fact_start", starts.Count > 0 ? starts.Min() : null);
                Set(task, "fact_end", total > 0 && done == total && ends.Count == total ? ends.Max() : null);

                if (_project is { IsDynamicDates: true } && total > 0)            //початкова та кінцева дати задачі визначаються її підзадачами
                {
                    var planStart = child.Where(chd => chd["plan_start"] is DateTime).Select(chd => (DateTime)chd["plan_start"]).ToList();
                    var planEnd = child.Where(chd => chd["plan_end"] is DateTime).Select(chd => (DateTime)chd["plan_end"]).ToList();
                    if (planStart.Count > 0) Set(task, "plan_start", planStart.Min());
                    if (planEnd.Count > 0) Set(task, "plan_end", planEnd.Max());

                }

            }
        }
        finally { _inRecalc = false; }

        UpdateDirty();
        RowsChanged?.Invoke(this, EventArgs.Empty);
        _grid.Invalidate();
    }


    private void QueueRecalc()
    {
        if (_recalcQueued) return;
        _recalcQueued = true;
        if (_grid.IsHandleCreated)
            _grid.BeginInvoke(new Action(() => { _recalcQueued = false; Recalc(); }));
        else
        {
            _recalcQueued = false;
            Recalc();
        }
    }

    private bool isRequiredEmpty(DataRow row, string field) => field switch
    {
        "number" => !TryParseNumber(Str(row, "number"), out _, out _, out _),
        "name" => IsNull(row, "name"),
        "plan_start" => IsNull(row, "plan_start"),
        "plan_end" => IsNull(row, "plan_end"),
        "login" => IsSubtask(row) && IsNull(row, "login"),
        _ => false
    };

    //фактичні дати за зміною статусу, правила такі самі як й на сервері
    //очікує, якщо обидві дати пусті.
    //у процесі, якщо був початок, але кінця немає
    //закінчено, якщо був початок та кінець
    private static void ApplyFactRules(DataRow row)
    {
        bool hasOriginal = row.RowState != DataRowState.Added && row.RowState != DataRowState.Detached;
        int? origStatus = hasOriginal ? (row["status", DataRowVersion.Original] as int?) : null;
        object origStart = hasOriginal ? row["fact_start", DataRowVersion.Original] : DBNull.Value;
        object origEnd = hasOriginal ? row["fact_end", DataRowVersion.Original] : DBNull.Value;
        int current = StatusOf(row);

        if (hasOriginal && origStatus == current)
        {
            Set(row, "fact_start", origStart);
            Set(row, "fact_end", origEnd);
            return;
        }

        object start = current == 1 ? DBNull.Value : (origStart is DateTime daySt ? daySt : DateTime.Today);
        object end = current == 3 ? (origStatus == 3 && origEnd is DateTime dayEnd ? dayEnd : DateTime.Today) : DBNull.Value;
        Set(row, "fact_start", start);
        Set(row, "fact_end", end);
    }

    private void UpdateDirty()
    {
        bool dirty = HasChanges;
        int changeCount = UnsavedCellChangeCount;
        if (dirty == _lastDirty && changeCount == _lastChangeCount) return;
        _lastDirty = dirty;
        _lastChangeCount = changeCount;
        DirtyChanged?.Invoke(this, EventArgs.Empty);
    }

    //права на змінення клітинки таблиці
    private bool CanEditNewRow(string field) =>
        _editMode
        && CanEditStructure
        && (field is "number" or "name" or "plan_start" or "plan_end");

    private bool CanEdit(DataRow row, string field)
    {
        int level = DbSession.AccessLevel;
        bool structure = _editMode && CanEditStructure; // CRUD та ALL, зміна задач та коли проєкт не захищений
        bool sub = IsSubtask(row), task = IsTask(row);

        switch (field)
        {
            case "chk":
                return true;
            case "number":
            case "name":
                return structure;
            case "plan_start":
            case "plan_end":
                if (!structure) return false;
                return !(task
                    && _project is { IsDynamicDates: true }
                    && Children(row).Count > 0);   // дати батьківської задачі рахуються з дочірніх підзадач     
            case "login":
                return structure && sub;
            case "status":
                if (!sub || !IsComplete(row)) return false;
                if (level >= 3) return true;
                return level == 2               //статус можна змінити на захищенному проєкті, важно це розуміти та пам'ятати
                    && string.Equals(Str(row, "login"), DbSession.Employee?.Login,
                    StringComparison.OrdinalIgnoreCase);
            default:
                return false;
        }
    }

    //події таблиці
    private string FieldOf(int columnIndex) =>
        _fieldByColumn.TryGetValue(_grid.Columns[columnIndex].Name, out var fld) ? fld : string.Empty;

    private DataRow? RowAt(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _grid.Rows.Count) return null;
        try
        {
            return (_grid.Rows[rowIndex].DataBoundItem as DataRowView)?.Row;
        }
        catch (IndexOutOfRangeException)
        {
            return null;
        }
    }

    private void OnCellBeginEdit(object? sender, DataGridViewCellCancelEventArgs evt)
    {
        string field = FieldOf(evt.ColumnIndex);
        var row = RowAt(evt.RowIndex);

        evt.Cancel = row is null ? !CanEditNewRow(field) : !CanEdit(row, field);
        if (!evt.Cancel && field == "number") _numberBeforeEdit = row is null ? null : Str(row, "number");
    }

    private void OnCellValidating(object? sender, DataGridViewCellValidatingEventArgs evt)
    {
        if (!_grid.IsCurrentCellInEditMode) return; //якщо клітинку не змінювали
        string field = FieldOf(evt.ColumnIndex);
        string text = Convert.ToString(evt.FormattedValue, CultureInfo.CurrentCulture)?.Trim() ?? string.Empty;
        var row = RowAt(evt.RowIndex);

        AppMessage? error = field switch
        {
            "number" => ValidateNumber(text, row),
            "login" => ValidateEmployee(text, row),
            "plan_start" or "plan_end" when text.Length > 0
            && !DateTime.TryParseExact(text, DateFormat, Uk, DateTimeStyles.None, out _) => Messages.InvalidDate,
            _ => null
        };

        var cell = _grid[evt.ColumnIndex, evt.RowIndex];
        if (error is null)
        {
            cell.ErrorText = string.Empty;
            return;
        }

        evt.Cancel = true;
        cell.ErrorText = error.Text;
        Status?.Invoke($"{error.Code}: {error.Text}");
    }

    private AppMessage? ValidateNumber(string text, DataRow? row)
    {
        if (text.Length == 0)
            return row is not null
                && row["id"] is int ? Messages.InvalidNumber : null;
        if (!TryParseNumber(text, out int major, out int? minor, out string norm))
            return Messages.InvalidNumber;

        bool sub = minor is not null;
        if (row is not null
            && row["id"] is int
            && sub != IsSubtask(row))
            return Messages.TypeChange;
        if (row is not null
            && norm == Str(row, "number"))
            return null; //номер не змінювався

        bool numberIsOccupied = Live().Any(r => r != row
            && Str(r, "number") == norm);
        if (numberIsOccupied && (row is null || string.IsNullOrEmpty(Str(row, "number"))))
            return Messages.DuplicateNumber;

        string parent = major.ToString(CultureInfo.InvariantCulture);
        if (sub
            && !Live().Any(candidate => IsTask(candidate)
            && Str(candidate, "number") == parent))
            return Messages.ParentMissing;

        if (!numberIsOccupied)
        {
            int lastSiblingNumber = Live()
                .Where(candidate => candidate != row
                    && (sub
                        ? IsSubtask(candidate) && Str(candidate, "number").StartsWith(parent + ".", StringComparison.Ordinal)
                        : IsTask(candidate)))
                .Select(candidate => TryParseNumber(Str(candidate, "number"), out int candidateMajor, out int? candidateMinor, out _)
                    ? sub ? candidateMinor ?? 0 : candidateMajor
                    : 0)
                .DefaultIfEmpty(0)
                .Max();
            int expected = lastSiblingNumber + 1;
            if ((sub ? minor!.Value : major) != expected)
                return Messages.NumberSequenceInvalid;
        }

        if (_project is { IsLimited: true })
        {
            if (!sub
                && _project.MaxTasks is int maxTasks
                && Live().Count(r => r != row
                    && IsTask(r)) >= maxTasks)
                return Messages.TaskLimit;
            if (sub
                && _project.MaxSubtasks is int maxSub
                && Live().Count(r => r != row
                    && IsSubtask(r)
                    && Str(r, "number").StartsWith(parent + ".", StringComparison.Ordinal)) >= maxSub)
                return Messages.SubtaskLimit;
        }

        return null;
    }

    private AppMessage? ValidateEmployee(string login, DataRow? row)
    {
        if (row is null || !IsSubtask(row) || string.IsNullOrWhiteSpace(login))
            return null;

        return HasDuplicateEmployee(row, login) ? Messages.DuplicateEmployeeForSubtask : null;
    }

    private bool HasDuplicateEmployee(DataRow row, string login)
    {
        string name = Str(row, "name").Trim();
        if (name.Length == 0 || row["plan_start"] is not DateTime start || row["plan_end"] is not DateTime end)
            return false;

        return Live().Any(other => other != row
            && IsSubtask(other)
            && string.Equals(Str(other, "name").Trim(), name, StringComparison.OrdinalIgnoreCase)
            && other["plan_start"] is DateTime otherStart && otherStart.Date == start.Date
            && other["plan_end"] is DateTime otherEnd && otherEnd.Date == end.Date
            && string.Equals(Str(other, "login"), login.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private void OnCellEndEdit(object? sender, DataGridViewCellEventArgs evt)
    {
        _grid[evt.ColumnIndex, evt.RowIndex].ErrorText = string.Empty;
        if (_grid.Rows[evt.RowIndex].DataBoundItem is not DataRowView drv)
        {
            QueueRecalc();
            return;
        }
        if (FieldOf(evt.ColumnIndex) == "number")
        {
            string current = Str(drv.Row, "number");
            if (TryParseNumber(current, out _, out _, out string norm)
                && norm != current)
            {
                drv["number"] = norm; //01 стає 1
                current = norm;
            }
            string? oldNumber = _numberBeforeEdit;
            if (!string.IsNullOrEmpty(oldNumber) && oldNumber != current)
            {
                var displaced = Live().FirstOrDefault(row => row != drv.Row
                    && Str(row, "number") == current);
                if (displaced is not null)
                {
                    RenumberChildren(current, oldNumber, displaced);
                    displaced["number"] = oldNumber;
                }
            }
            RenumberChildren(oldNumber, current, drv.Row);
            if (IsTask(drv.Row)) drv["login"] = DBNull.Value; //у задачі немає виконавця
        }
        QueueRecalc();
    }

    //Зміна номеру задачі змінює її підзадачі (1.2 стає 5.2)
    private void RenumberChildren(string? oldNumber, string newNumber, DataRow edited)
    {
        if (string.IsNullOrEmpty(oldNumber) || oldNumber == newNumber)
            return;
        if (oldNumber.Contains('.') || newNumber.Contains('.'))
            return;

        string prefix = oldNumber + ".";
        foreach (var child in Live().Where(row => row != edited
            && IsSubtask(row)
            && Str(row, "number").StartsWith(prefix, StringComparison.Ordinal)).ToList())
            child["number"] = newNumber + Str(child, "number")[oldNumber.Length..];
    }

    private void OnRowValidating(object? sender, DataGridViewCellCancelEventArgs evt)
    {
        var row = RowAt(evt.RowIndex);
        if (row is null) return;

        AppMessage? problem = IsSubtask(row) && HasDuplicateEmployee(row, Str(row, "login"))
            ? Messages.DuplicateEmployeeForSubtask
            : null;
        if (problem is null && row["plan_start"] is DateTime start && row["plan_end"] is DateTime end)
        {
            if (end < start) problem = Messages.DatesOrder;
            else if (_project is { IsDynamicDates: false })
            {
                if (IsSubtask(row)
                    && ParentOf(row) is { } parent
                    && parent["plan_start"] is DateTime planStart
                    && parent["plan_end"] is DateTime planEnd
                    && (start < planStart || end > planEnd))
                    problem = Messages.DatesOutOfRange;
                else if (IsTask(row)
                    && _project.Start is DateTime plan0
                    && _project.End is DateTime plan1
                    && (start < plan0 || end > plan1))
                    problem = Messages.DatesOutOfRange;
            }
        }

        _grid.Rows[evt.RowIndex].ErrorText = problem?.Text ?? string.Empty;
        if (problem is null)
            return;
        evt.Cancel = true;
        Status?.Invoke($"{problem.Code}: {problem.Text}");
    }

    private void OnCellFormatting(object? sender, DataGridViewCellFormattingEventArgs evt)
    {
        var row = RowAt(evt.RowIndex);
        if (row is null || evt.ColumnIndex < 0)
            return;
        string field = FieldOf(evt.ColumnIndex);

        if (IsTask(row))
        {
            evt.CellStyle.BackColor = TaskBack;
            evt.CellStyle.Font = _boldFont;
        }

        if (field is "fact_start" or "fact_end"
            && row[field] is DateTime fact
            && row[field == "fact_start" ? "plan_start" : "plan_end"] is DateTime plan)
        {
            if (fact.Date < plan.Date) evt.CellStyle.BackColor = Early;
            else if (fact.Date > plan.Date) evt.CellStyle.BackColor = Late;
        }

        if (IsDirty(row) && isRequiredEmpty(row, field)) evt.CellStyle.BackColor = Missing;
    }

    private void OnToolTip(object? sender, DataGridViewCellToolTipTextNeededEventArgs evt)
    {
        var row = RowAt(evt.RowIndex);
        if (row is null || evt.ColumnIndex < 0 || FieldOf(evt.ColumnIndex) != "login" || !IsTask(row))
            return;

        var employees = Children(row)
            .Select(child => Str(child, "login").Trim())
            .Where(login => login.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(login => login, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
        var summary = employees.Select(login =>
        {
            string role = _roleByLogin.TryGetValue(login, out var value) ? value : string.Empty;
            return $"{login}; {role}";
        });
        evt.ToolTipText = $"Виконавців: {employees.Count}"
            + (employees.Count == 0 ? string.Empty : Environment.NewLine + string.Join(Environment.NewLine, summary));
    }

    private void OnDataError(object? sender, DataGridViewDataErrorEventArgs evt)
    {
        evt.ThrowException = false; //системне вікно з винятком не з'являється
        if (evt.RowIndex < 0 || evt.ColumnIndex < 0)
            return;
        _grid[evt.ColumnIndex, evt.RowIndex].ErrorText = "Недопустиме значення.";
        Status?.Invoke("Недопустиме значення в клітинцію");
    }

    //підказка-автодоповнення під час введення логіну
    private void OnEditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs evt)
    {
        if (_grid.CurrentCell?.OwningColumn.Name == "TaskEmployee"
            && evt.Control is ComboBox cBox)
        {
            cBox.DropDownStyle = ComboBoxStyle.DropDown;
            cBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cBox.AutoCompleteSource = AutoCompleteSource.ListItems;
        }
    }

    //вибір статусу та виділення працює у той самий час
    private void OnDirtyState(object? sender, EventArgs evt)
    {
        if (!_grid.IsCurrentCellDirty)
            return;
        string? name = _grid.CurrentCell?.OwningColumn.Name;
        if (name is not ("TaskCheck" or "TaskStatus"))
            return;

        _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        if (name == "TaskStatus")
            _grid.BeginInvoke(new Action(() => { _grid.EndEdit(); _binding.EndEdit(); }));
    }

    //виділення задачі виділяє її дочірні підзадачі.
    //виділення підзадач виділяє батьківську задачу, тільки якщо виділені усі
    private bool _syncingChecks;
    private void OnCellValueChanged(object? sender, DataGridViewCellEventArgs evt)
    {
        if (_syncingChecks || evt.RowIndex < 0 || evt.ColumnIndex < 0 || FieldOf(evt.ColumnIndex) != "chk")
            return;
        var row = RowAt(evt.RowIndex);
        if (row is null)
            return;

        _syncingChecks = true;
        try
        {
            bool on = row["chk"] is true;
            if (IsTask(row))
                foreach (var chd in Children(row)) chd["chk"] = on;
            else if (IsSubtask(row)
                && ParentOf(row) is { } parent)
                parent["chk"] = Children(parent).All(chd => chd["chk"] is true);
        }
        finally { _syncingChecks = false; }
        _grid.Invalidate();
    }

    //видалення вручну
    //задача видаляється із підзадачами, строки позначаються видаленими до збереження
    private void OnUserDeletingRow(object? sender, DataGridViewRowCancelEventArgs evt)
    {
        evt.Cancel = true;
        if (!_editMode || !CanEditStructure || evt.Row is null || evt.Row.IsNewRow)
            return;
        if (evt.Row.DataBoundItem is not DataRowView drv)
            return;

        var row = drv.Row;
        var victims = new List<DataRow> { row };
        if (IsTask(row))
            victims.AddRange(Children(row));

        if (victims.Count > 1
            && MessageBox.Show(_owner, $"Видалити задачу {Str(row, "number")} разом із підзадачами ({victims.Count - 1})?",
            "Видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _grid.BeginInvoke(new Action(() =>
        {
            foreach (var vic in victims) vic.Delete(); //нові рядки зникають, збережені очікують збереження
            QueueRecalc();
        }));    
    }
}

