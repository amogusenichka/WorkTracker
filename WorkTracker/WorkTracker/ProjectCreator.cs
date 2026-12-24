using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WorkTracker.Data;
using WorkTracker.UI;
using System.Text.RegularExpressions;
using System.Globalization;

namespace WorkTracker;

public partial class ProjectCreator : Form
{

    private DataTable _employees = new();
    private DataView? _availableView; //chosen = false
    private DataView? _chosenView; //chosen = true;
    private int? _responsibleId; //відповідальний додається сервером та не відображається в обох списках
    private bool _busy;

    public ProjectInfo? CreatedProject { get; private set; }

    public ProjectCreator()
    {
        InitializeComponent();
        //ALL може вибрати відповідального зі списку, CRUD бачить себе як відповідального
        bool isAll = DbSession.AccessLevel >= 4;
        string myLogin = DbSession.Employee?.Login ?? string.Empty;
        ProjectCreatorProjectResponsibleInput.Enabled = isAll;
        _responsibleId = isAll ? null : DbSession.Employee?.EmployeeId;

        if (!isAll)
        {
            ProjectCreatorProjectResponsibleInput.Items.Add(myLogin);
            ProjectCreatorProjectResponsibleInput.SelectedIndex = 0;
        }
        //Secure під час створення проєкту недоступний, вмикається тільки при змінені проєкту.
        ProjectCreatorStructureSecureCheck.Checked = false;
        ProjectCreatorStructureSecureCheck.Enabled = false;

        ProjectCreatorVariablesTasksLimitInput.Minimum = 1;
        ProjectCreatorVariablesSubtasksLimitInput.Minimum = 1;

        ProjectCreatorVariablesDynamicDatesCheck.CheckedChanged += (_, _) => UpdateEnabledState();
        ProjectCreatorVariablesLimitTasksCheck.CheckedChanged += (_, _) => UpdateEnabledState();
        ProjectCreatorProjectResponsibleInput.TextChanged += (_, _) => OnResponsibleChanged();
        ProjectCreatorEmployeeInput.TextChanged += (_, _) => ApplyFilter();
        ProjectCreatorEmployeesAddButton.Click += (_, _) => Move(ProjectCreatorEmployeesList, toChosen: true);
        ProjectCreatorEmployeesRemoveButton.Click += (_, _) => Move(ProjectCreatorEmployeesChosenList, toChosen: false);
        ProjectCreatorEmployeesList.DoubleClick += (_, _) => Move(ProjectCreatorEmployeesList, toChosen: true);
        ProjectCreatorEmployeesChosenList.DoubleClick += (_, _) => Move(ProjectCreatorEmployeesChosenList, toChosen: false);
        ProjectCreatorCreateButton.Click += ProjectCreatorCreateButton_Click;

        Shown += async (_, _) => await LoadEmployeesAsync();
        UpdateEnabledState();

    }

    //доступність полей
    private void UpdateEnabledState()
    {
        bool dynamicDates = ProjectCreatorVariablesDynamicDatesCheck.Checked;
        ProjectCreatorVariablesDateTimeStart.Enabled = !dynamicDates;
        ProjectCreatorVariablesDateTimeEnd.Enabled = !dynamicDates;

        bool limited = ProjectCreatorVariablesLimitTasksCheck.Checked;
        ProjectCreatorVariablesTasksLimitInput.Enabled = limited;
        ProjectCreatorVariablesSubtasksLimitInput.Enabled = limited;
    }

    private void OnResponsibleChanged()
    {
        // selectedvalue повертає тільки int оскліьки при налаштуванні воно може повернути не число
        if (DbSession.AccessLevel < 4) return;
        _responsibleId = ProjectCreatorProjectResponsibleInput.SelectedValue is int id ? id : null;
        ApplyFilter();
    }

    //будь яка частина логін;роль може бути пустою. пошук за входження або регістр неважливі, бо DataTable.CaseSensitive по замовченю False. Один фільтр працює на обидва списка
    private void ApplyFilter()
    {
        if (_availableView is null || _chosenView is null) return;

        var parts = ProjectCreatorEmployeeInput.Text.Split(';', 2);
        string login = parts[0].Trim();
        string role = parts.Length > 1 ? parts[1].Trim() : string.Empty;

        var conditions = new List<string>();
        if (login.Length > 0) conditions.Add($"[login] LIKE '%{EscapeLike(login)}%'");
        if (role.Length > 0) conditions.Add($"[role] LIKE '%{EscapeLike(role)}%'");
        if (_employees.Columns.Contains("access_level")) conditions.Add("[access_level] < 4");
        else if (_employees.Columns.Contains("access_role")) conditions.Add("[access_role] <> 'ALL'");
        if (_responsibleId is int rid) conditions.Add($"[employee_id] <> {rid}");

        string tail = conditions.Count == 0 ? string.Empty : " AND " + string.Join(" AND ", conditions);
        _availableView.RowFilter = "[chosen] = false" + tail;
        _chosenView.RowFilter = "[chosen] = true" + tail;

    }
    // службові символи like переходять у []
    private static string EscapeLike(string str) =>
        Regex.Replace(str.Replace("'", "''"), @"[\[\]%*]", "[$0]");

    private static bool IsAdministrator(DataRow row) =>
        row.Table.Columns.Contains("access_level")
            ? Convert.ToInt32(row["access_level"]) >= 4
            : row.Table.Columns.Contains("access_role")
                && string.Equals(row["access_role"] as string, "ALL", StringComparison.OrdinalIgnoreCase);

    //одна таблица на обидва списки, а колонка chosen вирішує у який список строка попадає
    private void Move(DataGridView source, bool toChosen)
    {
        var rows = source.SelectedRows.Cast<DataGridViewRow>()
            .Select(read => ((DataRowView)read.DataBoundItem).Row)
            .ToList(); //джерело змінюється під час підбору
        foreach (var row in rows) row["chosen"] = toChosen;
    }
    private async Task LoadEmployeesAsync()
    {
        try
        {
            var table = await DbApi.GetEmployeesAsync();
            if (IsDisposed) return;

            bool uk = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "uk";
            table.Columns.Add(new DataColumn("role", typeof(string)));
            table.Columns.Add(new DataColumn("chosen", typeof(bool)));
            foreach (DataRow row in table.Rows)
            {
                row["role"] = uk ? row["business_role_uk"] : row["business_role_en"];
                row["chosen"] = false;
            }
            table.AcceptChanges();
            _employees = table;

            _availableView = new DataView(_employees);
            _chosenView = new DataView(_employees);
            SetupEmployeeGrid(ProjectCreatorEmployeesList, _availableView);
            SetupEmployeeGrid(ProjectCreatorEmployeesChosenList, _chosenView);

            if (DbSession.AccessLevel >= 4)
            {
                //Відповідальним може бути лише користувач із рівнем CRUD; адміністратори ALL не є учасниками проєкту.
                var responsibles = new DataView(_employees);
                if (_employees.Columns.Contains("access_level"))
                {
                    responsibles.RowFilter = "[access_level] = 3";
                }
                else if (_employees.Columns.Contains("access_role"))
                {
                    responsibles.RowFilter = "[access_role] = 'CRUD'";
                    Notify.Show(this, new AppMessage(
                        "CFG-001",
                        Severity.Warning,
                        "Процедура сервера usp_GetEmployees не повертає рівень доступу. Список відповідальних обмежено користувачами CRUD."));
                }
                else
                {
                    responsibles.RowFilter = "1 = 0";
                    Notify.Show(this, new AppMessage(
                        "CFG-001",
                        Severity.Warning,
                        "Процедура сервера usp_GetEmployees не повертає рівень доступу або роль. Неможливо безпечно визначити доступних відповідальних."));
                }
                ProjectCreatorProjectResponsibleInput.DataSource = responsibles;
                ProjectCreatorProjectResponsibleInput.DisplayMember = "login";
                ProjectCreatorProjectResponsibleInput.ValueMember = "employee_id";
                ProjectCreatorProjectResponsibleInput.SelectedIndex = -1; //вибір обов'язковий
            }
            ApplyFilter();
        }
        catch (Exception ex)
        {
            if (!IsDisposed) Notify.ShowException(this, ex);
        }
    }

    private static void SetupEmployeeGrid(DataGridView grid, DataView view)
    {
        grid.AutoGenerateColumns = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = true;

        if (grid.Columns.Count == 0)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "login",
                HeaderText = "Логін",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "role",
                HeaderText = "Роль",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }
        grid.DataSource = view;
    }
    private async void ProjectCreatorCreateButton_Click(object sender, EventArgs e)
    {
        if (_busy) return;

        string name = ProjectCreatorProjectNameInput.Text.Trim();
        if (name.Length == 0)
        {
            Notify.Show(this, Messages.ProjectNameEmpty);
            ProjectCreatorProjectNameInput.Focus();
            return;
        }

        string? responsibleLogin = null;
        if (DbSession.AccessLevel >= 4)
        {
            responsibleLogin = (ProjectCreatorProjectResponsibleInput.SelectedItem as DataRowView)?["login"] as string;
            if (responsibleLogin is null) //якщо пустий рядок бао текст, якого не має у списку
            {
                Notify.Show(this, Messages.ResponsibleNotSelected);
                ProjectCreatorProjectResponsibleInput.Focus();
                return;
            }
        }

        bool dynamicDates = ProjectCreatorVariablesDynamicDatesCheck.Checked;
        if (!dynamicDates && ProjectCreatorVariablesDateTimeEnd.Value.Date <
            ProjectCreatorVariablesDateTimeStart.Value.Date)
        {
            Notify.Show(this, Messages.ProjectDatesInvalid);
            return;
        }

        bool limited = ProjectCreatorVariablesLimitTasksCheck.Checked;
        var memberIds = _employees.AsEnumerable()
            .Where(read => read.Field<bool>("chosen") && !IsAdministrator(read))
            .Select(read => Convert.ToInt32(read["employee_id"]))
            .Where(id => id != _responsibleId) //відповідальний автоматично стає учасником проєкту
            .ToList();

        var project = new NewProject
        {
            Name = name,
            ResponsibleLogin = responsibleLogin,
            IsLinear = ProjectCreatorStructureLinearCheck.Checked,
            IsDynamicDates = dynamicDates,
            Start = dynamicDates ? null : ProjectCreatorVariablesDateTimeStart.Value.Date,
            End = dynamicDates ? null : ProjectCreatorVariablesDateTimeEnd.Value.Date,
            IsLimited = limited,
            MaxTasks = limited ? (int)ProjectCreatorVariablesTasksLimitInput.Value : null,
            MaxSubtasks = limited ? (int)ProjectCreatorVariablesSubtasksLimitInput.Value : null,
            MemberIds = memberIds
        };

        _busy = true;
        ProjectCreatorCreateButton.Enabled = false;
        UseWaitCursor = true;
        Exception? error = null;
        try
        {
            CreatedProject = await DbApi.CreateProjectAsync(project);
        }
        catch (Exception ex)
        {
            error = ex;
        }

        if (IsDisposed) return;
        _busy = false;
        ProjectCreatorCreateButton.Enabled = true;
        UseWaitCursor = false;

        if (error is not null)
        {
            Notify.ShowException(this, error);
            //50013 - ім'я зайнято, 50014 - відповідаючий не підходить й так далі
            //після 50002 можна запропонувати додатовий вхід пізніше
            return;
        }
        DbSession.SetProject(CreatedProject);
        DialogResult = DialogResult.OK;
    }
    
}
