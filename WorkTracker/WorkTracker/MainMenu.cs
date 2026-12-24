
using System.ComponentModel.Design;
using System.Globalization;

using WorkTracker.Data;

namespace WorkTracker
{
    public partial class MainMenu : Form
    {
        private readonly ProjectTableController _tasks;
        private readonly ProjectTableFilters _filters;
        private int? _loadedProjectId;
        private const int AutoSaveIntervalSeconds = 300;
        private int _autoSaveSecondsRemaining = AutoSaveIntervalSeconds;

        public MainMenu()
        {
            InitializeComponent();

            StateHint.TextChanged += OnStateHintTextChanged;
            DbSession.Changed += OnSessionChanged;
            Shown += (_, _) => ShowConnectionDialog();
            ConnectionTool.Click += (_, _) => ShowConnectionDialog();

            _tasks = new ProjectTableController(ProjectTable, this);
            _filters = new ProjectTableFilters(
                _tasks,
                TaskNumberFilterBox,
                TaskEmployeeFilterBox,
                TaskRoleFilterBox,
                TaskStatusFilterBox,
                DateTimeFilterBox,
                DateTimeFilterCheck);
            _tasks.DirtyChanged += (_, _) => UpdateUiState();
            UpdateUiState();
            _tasks.Status += text => StateHint.Text = text;
            _tasks.SessionExpired += (_, _) => ShowConnectionDialog();
            EditTaskCreateOption.CheckedChanged += async (_, _) =>
            {
                if (EditTaskCreateOption.Checked)
                {
                    _tasks.EditMode = true;
                    if (!_tasks.EditMode) EditTaskCreateOption.Checked = false;
                    else ResetAutoSaveCountdown();
                }
                else if (_tasks.EditMode && !await _tasks.FinishEditingAsync())
                {
                    EditTaskCreateOption.Checked = true;
                }
                else
                {
                    AutoSaveTimerString.Text = "00:00";
                    _autoSaveSecondsRemaining = AutoSaveIntervalSeconds;
                }
            };
            SaveChangesSaveOption.Click += async (_, _) =>
            {
                if (await _tasks.SaveAsync(silent: false))
                {
                    if (!_tasks.HasCompletelyEmptyRows) _tasks.EditMode = false;
                    if (!_tasks.EditMode) EditTaskCreateOption.Checked = false;
                    ResetAutoSaveCountdown();
                }
            };
            AutoSaveTimer.Tick += OnAutoSaveTimerTick;
            AutoSaveTimerString.Text = "00:00";

            DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
            RealDateHeader.Text = dateOnly.ToString();


        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DbSession.Changed -= OnSessionChanged;
            _filters.Dispose();
            base.OnFormClosed(e);
        }

        private void OnSessionChanged(object? sender, EventArgs e)
        {
            UpdateUiState();

            int? id = DbSession.CurrentProject?.ProjectId;
            if (id != _loadedProjectId)
            {
                _loadedProjectId = id;
                if (DbSession.CurrentProject is { } project) _ = _tasks.LoadAsync(project);
                else _tasks.Clear();
            }

        }

        private void ShowConnectionDialog()
        {
            using var connectionMenu = new ConnectionMenu();
            connectionMenu.ShowDialog();

            //виклик вікна створювача проєктів для перегляду та тестування
            //using var projectMenu = new ProjectCreator();
            //projectMenu.ShowDialog();
        }

        private void CreateProjectCreateOption_Click(object sender, EventArgs e)
        {
            using var projectCreator = new ProjectCreator();
            projectCreator.ShowDialog();
        }

        private void UpdateUiState()
        {
            bool loggedIn = DbSession.State >= AppState.LoggedIn;
            bool open = DbSession.State == AppState.ProjectOpen;
            bool canEdit = open && DbSession.AccessLevel >= 3; //CRUD та ALL

            this.ProjectNameHeader.Text = DbSession.CurrentProject?.Name ?? "-";
            this.LoginHeader.Text = DbSession.Employee is { } emp ? $"{emp.Login} ({emp.BusinessRole(CultureInfo.CurrentUICulture)})"
                : "-";
            UnsavedChangesCount.Text = _tasks.UnsavedCellChangeCount.ToString(CultureInfo.InvariantCulture);

            SaveTool.Enabled = open;
            ViewTool.Enabled = open;
            CreateTool.Enabled = loggedIn && DbSession.AccessLevel >= 3; //змінення задач проєкту тільки при open
            EditProjectTool.Enabled = open;
            AutoSaveTimer.Enabled = open;
            if (!open)
            {
                AutoSaveTimerString.Text = "00:00";
                _autoSaveSecondsRemaining = AutoSaveIntervalSeconds;
            }
        }

        private async void OnAutoSaveTimerTick(object? sender, EventArgs e)
        {
            if (!_tasks.EditMode)
            {
                AutoSaveTimerString.Text = "00:00";
                _autoSaveSecondsRemaining = AutoSaveIntervalSeconds;
                return;
            }

            _autoSaveSecondsRemaining = Math.Max(0, _autoSaveSecondsRemaining - 1);
            AutoSaveTimerString.Text = TimeSpan.FromSeconds(_autoSaveSecondsRemaining).ToString(@"mm\:ss");
            if (_autoSaveSecondsRemaining > 0) return;

            _autoSaveSecondsRemaining = AutoSaveIntervalSeconds;
            AutoSaveTimerString.Text = TimeSpan.FromSeconds(_autoSaveSecondsRemaining).ToString(@"mm\:ss");
            await _tasks.SaveAsync(silent: true);
        }

        private void ResetAutoSaveCountdown()
        {
            _autoSaveSecondsRemaining = AutoSaveIntervalSeconds;
            AutoSaveTimerString.Text = _tasks.EditMode
                ? TimeSpan.FromSeconds(_autoSaveSecondsRemaining).ToString(@"mm\:ss")
                : "00:00";
        }

        private int _stateHintWarningToggleCount;

        private void OnStateHintTextChanged(object? sender, EventArgs e)
        {
            if (!StateHint.Text.Contains("ERR-", StringComparison.OrdinalIgnoreCase))
                return;

            StateHintWarningTimer.Stop();
            StateHintWarning.Visible = false;
            _stateHintWarningToggleCount = 0;
            System.Media.SystemSounds.Exclamation.Play();
            StateHintWarningTimer.Start();
        }

        private void StateHintWarningTimer_Tick(object? sender, EventArgs e)
        {
            StateHintWarning.Visible = !StateHintWarning.Visible;
            _stateHintWarningToggleCount++;

            if (_stateHintWarningToggleCount >= 6)
            {
                StateHintWarningTimer.Stop();
                StateHintWarning.Visible = false;
            }
        }
    }
}
