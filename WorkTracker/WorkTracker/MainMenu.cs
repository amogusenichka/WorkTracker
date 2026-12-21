
using System.Globalization;

using WorkTracker.Data;

namespace WorkTracker
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();

            DbSession.Changed += OnSessionChanged;
            Shown += (_, _) => ShowConnectionDialog();
            ConnectionTool.Click += (_, _) => ShowConnectionDialog();
            UpdateUiState();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DbSession.Changed -= OnSessionChanged;
            base.OnFormClosed(e);
        }

        private void OnSessionChanged(object? sender, EventArgs e) => UpdateUiState();

        private void ShowConnectionDialog()
        {
            using var connectionMenu = new ConnectionMenu();
            connectionMenu.ShowDialog();
            
            //Виклик вікна створювача проєктів для перегляду та тестування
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

            SaveTool.Enabled = open;
            ViewTool.Enabled = open;
            CreateTool.Enabled = loggedIn && DbSession.AccessLevel >= 3; //змінення задач проєкту тільки при open
            EditProjectTool.Enabled = open;
            AutoSaveTimer.Enabled = open;
        }
    }
}
