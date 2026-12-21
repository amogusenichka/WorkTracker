
using WorkTracker.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using System.Configuration;
using WorkTracker.UI;
using System.Data;


namespace WorkTracker
{
    public partial class ConnectionMenu : Form
    {

        private enum Step { Server, Login, Project }

        //пустушка для входу та серверу, живуть поки працює застосунок
        private static string _draftServer = string.Empty;
        private static string _draftLogin = string.Empty;
        private CancellationTokenSource? _cTokenSource;

        private Step _step = Step.Server;
        public string? ConnectionString { get; private set; } // заповнюється при успішній перевірці.

        public ConnectionMenu()
        {
            InitializeComponent();

            ServerConnectionCancelAllButton.DialogResult = DialogResult.Cancel;
            CancelButton = ServerConnectionCancelAllButton;

            Shown += ConnectionMenu_Shown;
            FormClosing += (_, _) =>
            {
                _cTokenSource?.Cancel();
                _draftServer = ServerConnectionInput.Text;
                if (DbSession.Employee is null) _draftLogin = LoginServerInput.Text;
            };
        }

        //вікно повертається на той крок, на якому залишився користувач. пароль не зберігається, поки живий токен
        private async void ConnectionMenu_Shown(object? sender, EventArgs e)
        {
            if (DbSession.ConnectionString is null)
            {
                ServerConnectionInput.Text = _draftServer.Length > 0
                    ? _draftServer
                    : DbApi.AppSettings.Load().LastServer ?? string.Empty;
                SetStep(Step.Server);
                return;
            }

            ServerConnectionInput.Text = DbSession.Server;

            if (DbSession.Employee is null)
            {
                LoginServerInput.Text = _draftLogin;
                SetStep(Step.Login);
                return;
            }

            LoginServerInput.Text = DbSession.Employee.Login;
            SetStep(Step.Project);
            await LoadProjectsAsync(DbSession.CurrentProject?.ProjectId);
        }

        private async void ServerConnectButton_Click(object? sender, EventArgs e)
        {
            if (_cTokenSource is not null)
            {
                _cTokenSource.Cancel();
                return;
            }

            _cTokenSource = new CancellationTokenSource();
            AppMessage? error = null;
            bool confirmed = false;

            ServerConnectButton.Text = "Скасувати";
            ServerConnectionInput.Enabled = false;

            try
            {
                var result = await DbGateway.CheckServerAsync(ServerConnectionInput.Text, _cTokenSource.Token);

                if (result.Success)
                {
                    confirmed = true;
                    ServerConnectionInput.Text = result.NormalizedServer;
                    DbSession.SetConnection(result.NormalizedServer!, result.ConnectionString!);

                    var settings = DbApi.AppSettings.Load();
                    settings.LastServer = result.NormalizedServer;
                    settings.Save();
                }
                else if (result.Error != ConnectionError.Cancelled)
                {
                    error = Messages.FromConnection(result.Error, result.TechnicalDetails);
                }
            }
            finally
            {
                _cTokenSource.Dispose();
                _cTokenSource = null;
            }

            if (IsDisposed) return; // якщо вікно закрили під час перевірки

            ServerConnectButton.Text = "Підключення";
            SetStep(confirmed ? Step.Login : Step.Server);
            if (error is not null) Notify.Show(this, error);
            if (confirmed) LoginServerInput.Focus();
        }

        private async void AccountLoginButton_Click(object? sender, EventArgs e)
        {
            AccountLoginButton.Enabled = false;

            var login = LoginServerInput.Text.Trim();
            var password = PasswordServerInput.Text;
            if (login.Length == 0 || password.Length == 0)
            {
                Notify.Show(this, Messages.LoginEmpty);
                SetBusy(false);
                return;
            }

            _cTokenSource = new CancellationTokenSource();
            var cToken = _cTokenSource.Token;
            Exception? error = null;
            bool loggedIn = false;

            SetBusy(true);

            try
            {
                var result = await DbApi.LoginAsync(login, password, cToken);
                DbSession.SetLogin(result.Employee, result.Token, result.ExpiresAt);
                loggedIn = true;
            }
            catch (Exception ex)
            {
                AccountLoginButton.Enabled = true;
                if (!cToken.IsCancellationRequested) error = ex; //закриття вікна не рахується за помилку, щоб exception повертав деталі            

            }
            finally
            {
                _cTokenSource.Dispose();
                _cTokenSource = null;
            }

            if (IsDisposed) return;
            PasswordServerInput.Clear();
            SetBusy(false); //пароль не залишається у полі

            if (error != null)
            {
                PasswordServerInput.Focus();
                Notify.ShowException(this, error);
                return;
            }

            if (loggedIn)
            {
                SetStep(Step.Project);
                await LoadProjectsAsync(selectId: null);
            }
        }

        private async void AccountChangeButton_Click(object? sender, EventArgs e)
        {
            // можливо можна створити виклик вікна, щоб відобразити незбережені зміни та запитати користувача
            // десь у майбутніх версіях, в цілому якщо користувач знає що робить - це необов'язково, це просто safety-check feature
            SetBusy(true);
            await DbApi.LogoutAsync();
            DbSession.ClearUser();
            if (IsDisposed) return;

            ServerConnectionProjectList.Items.Clear();
            SetBusy(false);
            SetStep(Step.Login);
            LoginServerInput.Focus();
        }

        private void ServerConnectionProjectList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ServerConnectionProjectChoose.Enabled = ServerConnectionProjectList.SelectedItem is ProjectInfo;
        }

        private void ServerConnectionProjectChoose_Click(object? sender, EventArgs e)
        {
            if (ServerConnectionProjectList.SelectedItem is not ProjectInfo project)
            {
                Notify.Show(this, Messages.ProjectNotSelected);
                return;
            }
                DbSession.SetProject(project);
            DialogResult = DialogResult.OK;
        }

        private async void ServerConnectionChangeServerButton_Click(object? sender, EventArgs e)
        {
            SetBusy(true);
            await DbApi.LogoutAsync();
            DbSession.Clear();
            if (IsDisposed) return;

            ServerConnectionProjectList.Items.Clear();
            PasswordServerInput.Clear();
            SetBusy(false);
            SetStep(Step.Server);
            ServerConnectionInput.Focus();
        }

        private async Task LoadProjectsAsync(int? selectId)
        {
            ServerConnectionProjectList.Items.Clear();
            try
            {
                var projects = await DbApi.GetMyProjectsAsync();
                if (IsDisposed) return;

                foreach (var project in projects) ServerConnectionProjectList.Items.Add(project);

                if (projects.Count == 0)
                {
                    Notify.Show(this, Messages.NoProjects);
                    return;
                }
                ServerConnectionProjectList.SelectedItem = projects.FirstOrDefault(project => project.ProjectId == selectId) ?? projects[0];
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                if (ex is SqlException { Number: 50002 })
                {
                    DbSession.ClearUser();
                    SetStep(Step.Login);
                }
                Notify.ShowException(this, ex);
            }
        }

        private void SetStep(Step step)
        {
            _step = step;
            bool server = step == Step.Server,
                 login = step == Step.Login,
                 project = step == Step.Project;

            ServerConnectionInput.Enabled = server;
            ServerConnectButton.Enabled = server;
            ServerConnectionChangeServerButton.Enabled = !server;

            LoginServerInput.Enabled = login;
            PasswordServerInput.Enabled = login;
            AccountLoginButton.Enabled = login;
            AccountChangeButton.Enabled = project;

            ServerConnectionProjectList.Enabled = project;
            ServerConnectionProjectChoose.Enabled = project;

            AcceptButton = server ? ServerConnectButton : login ? AccountLoginButton : ServerConnectionProjectChoose;// клавішка enter викликає виконання дій 

        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            foreach (Control cont in Controls)
                if (cont != ServerConnectionCancelAllButton) cont.Enabled = !busy;
            if (!busy) SetStep(_step);
        }
    }
}
