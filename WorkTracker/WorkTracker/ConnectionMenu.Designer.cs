namespace WorkTracker
{
    partial class ConnectionMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ServerConnectionHeader = new GroupBox();
            ServerConnectionHint1 = new Label();
            ServerConnectionChangeServerButton = new Button();
            ServerConnectButton = new Button();
            ServerConnectionInput = new TextBox();
            ServerConnectionHint2 = new Label();
            LoginConnectionHeader = new GroupBox();
            AccountChangeButton = new Button();
            AccountLoginButton = new Button();
            ConnectionSessionTimer = new Label();
            ConnectionSessionPointer = new Label();
            PasswordServerInput = new TextBox();
            LoginServerInput = new TextBox();
            PasswordConnectionPointer = new Label();
            LoginConnectionPointer = new Label();
            ProjectListConnectionHeader = new GroupBox();
            ServerConnectionCancelAllButton = new Button();
            SaveChangesConnectionButton = new Button();
            ServerConnectionProjectChoose = new Button();
            ServerConnectionProjectList = new ListBox();
            ServerConnectionHeader.SuspendLayout();
            LoginConnectionHeader.SuspendLayout();
            ProjectListConnectionHeader.SuspendLayout();
            SuspendLayout();
            // 
            // ServerConnectionHeader
            // 
            ServerConnectionHeader.Controls.Add(ServerConnectionHint1);
            ServerConnectionHeader.Controls.Add(ServerConnectionChangeServerButton);
            ServerConnectionHeader.Controls.Add(ServerConnectButton);
            ServerConnectionHeader.Controls.Add(ServerConnectionInput);
            ServerConnectionHeader.Controls.Add(ServerConnectionHint2);
            ServerConnectionHeader.Location = new Point(0, 0);
            ServerConnectionHeader.Margin = new Padding(0);
            ServerConnectionHeader.Name = "ServerConnectionHeader";
            ServerConnectionHeader.Size = new Size(386, 126);
            ServerConnectionHeader.TabIndex = 0;
            ServerConnectionHeader.TabStop = false;
            ServerConnectionHeader.Text = "Сервер";
            // 
            // ServerConnectionHint1
            // 
            ServerConnectionHint1.AutoSize = true;
            ServerConnectionHint1.Location = new Point(13, 19);
            ServerConnectionHint1.Name = "ServerConnectionHint1";
            ServerConnectionHint1.Size = new Size(270, 15);
            ServerConnectionHint1.TabIndex = 5;
            ServerConnectionHint1.Text = "Введіть адресу сервера або іменний екземпляр:\r\n";
            // 
            // ServerConnectionChangeServerButton
            // 
            ServerConnectionChangeServerButton.Enabled = false;
            ServerConnectionChangeServerButton.Location = new Point(122, 85);
            ServerConnectionChangeServerButton.Name = "ServerConnectionChangeServerButton";
            ServerConnectionChangeServerButton.Size = new Size(122, 22);
            ServerConnectionChangeServerButton.TabIndex = 4;
            ServerConnectionChangeServerButton.Text = "Змінити сервер";
            ServerConnectionChangeServerButton.UseVisualStyleBackColor = true;
            ServerConnectionChangeServerButton.Click += ServerConnectionChangeServerButton_Click;
            // 
            // ServerConnectButton
            // 
            ServerConnectButton.Location = new Point(19, 85);
            ServerConnectButton.Name = "ServerConnectButton";
            ServerConnectButton.Size = new Size(97, 22);
            ServerConnectButton.TabIndex = 3;
            ServerConnectButton.Text = "Підключення";
            ServerConnectButton.UseVisualStyleBackColor = true;
            ServerConnectButton.Click += ServerConnectButton_Click;
            // 
            // ServerConnectionInput
            // 
            ServerConnectionInput.Location = new Point(18, 55);
            ServerConnectionInput.Name = "ServerConnectionInput";
            ServerConnectionInput.Size = new Size(226, 23);
            ServerConnectionInput.TabIndex = 2;
            // 
            // ServerConnectionHint2
            // 
            ServerConnectionHint2.AutoSize = true;
            ServerConnectionHint2.Location = new Point(13, 34);
            ServerConnectionHint2.Name = "ServerConnectionHint2";
            ServerConnectionHint2.Size = new Size(296, 15);
            ServerConnectionHint2.TabIndex = 1;
            ServerConnectionHint2.Text = "(напр. 127.0.0.1,27010 або SERVERNAME\\SQLEXPRESS)";
            // 
            // LoginConnectionHeader
            // 
            LoginConnectionHeader.Controls.Add(AccountChangeButton);
            LoginConnectionHeader.Controls.Add(AccountLoginButton);
            LoginConnectionHeader.Controls.Add(ConnectionSessionTimer);
            LoginConnectionHeader.Controls.Add(ConnectionSessionPointer);
            LoginConnectionHeader.Controls.Add(PasswordServerInput);
            LoginConnectionHeader.Controls.Add(LoginServerInput);
            LoginConnectionHeader.Controls.Add(PasswordConnectionPointer);
            LoginConnectionHeader.Controls.Add(LoginConnectionPointer);
            LoginConnectionHeader.Location = new Point(0, 126);
            LoginConnectionHeader.Margin = new Padding(0);
            LoginConnectionHeader.Name = "LoginConnectionHeader";
            LoginConnectionHeader.Size = new Size(386, 138);
            LoginConnectionHeader.TabIndex = 1;
            LoginConnectionHeader.TabStop = false;
            LoginConnectionHeader.Text = "Вхід";
            // 
            // AccountChangeButton
            // 
            AccountChangeButton.Enabled = false;
            AccountChangeButton.Location = new Point(265, 83);
            AccountChangeButton.Name = "AccountChangeButton";
            AccountChangeButton.Size = new Size(75, 23);
            AccountChangeButton.TabIndex = 7;
            AccountChangeButton.Text = "Змінити";
            AccountChangeButton.UseVisualStyleBackColor = true;
            AccountChangeButton.Click += AccountChangeButton_Click;
            // 
            // AccountLoginButton
            // 
            AccountLoginButton.Enabled = false;
            AccountLoginButton.Location = new Point(169, 83);
            AccountLoginButton.Name = "AccountLoginButton";
            AccountLoginButton.Size = new Size(75, 23);
            AccountLoginButton.TabIndex = 6;
            AccountLoginButton.Text = "Увійти";
            AccountLoginButton.UseVisualStyleBackColor = true;
            AccountLoginButton.Click += AccountLoginButton_Click;
            // 
            // ConnectionSessionTimer
            // 
            ConnectionSessionTimer.AutoSize = true;
            ConnectionSessionTimer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ConnectionSessionTimer.Location = new Point(250, 43);
            ConnectionSessionTimer.Name = "ConnectionSessionTimer";
            ConnectionSessionTimer.Size = new Size(38, 15);
            ConnectionSessionTimer.TabIndex = 5;
            ConnectionSessionTimer.Text = "00:00";
            // 
            // ConnectionSessionPointer
            // 
            ConnectionSessionPointer.AutoSize = true;
            ConnectionSessionPointer.Location = new Point(187, 43);
            ConnectionSessionPointer.Name = "ConnectionSessionPointer";
            ConnectionSessionPointer.Size = new Size(57, 15);
            ConnectionSessionPointer.TabIndex = 4;
            ConnectionSessionPointer.Text = "Час сесії:";
            // 
            // PasswordServerInput
            // 
            PasswordServerInput.Enabled = false;
            PasswordServerInput.Location = new Point(25, 84);
            PasswordServerInput.Name = "PasswordServerInput";
            PasswordServerInput.Size = new Size(126, 23);
            PasswordServerInput.TabIndex = 3;
            // 
            // LoginServerInput
            // 
            LoginServerInput.Enabled = false;
            LoginServerInput.Location = new Point(25, 40);
            LoginServerInput.Name = "LoginServerInput";
            LoginServerInput.Size = new Size(126, 23);
            LoginServerInput.TabIndex = 2;
            // 
            // PasswordConnectionPointer
            // 
            PasswordConnectionPointer.AutoSize = true;
            PasswordConnectionPointer.Location = new Point(25, 66);
            PasswordConnectionPointer.Name = "PasswordConnectionPointer";
            PasswordConnectionPointer.Size = new Size(52, 15);
            PasswordConnectionPointer.TabIndex = 1;
            PasswordConnectionPointer.Text = "Пароль:";
            // 
            // LoginConnectionPointer
            // 
            LoginConnectionPointer.AutoSize = true;
            LoginConnectionPointer.Location = new Point(25, 24);
            LoginConnectionPointer.Name = "LoginConnectionPointer";
            LoginConnectionPointer.Size = new Size(40, 15);
            LoginConnectionPointer.TabIndex = 0;
            LoginConnectionPointer.Text = "Логін:";
            // 
            // ProjectListConnectionHeader
            // 
            ProjectListConnectionHeader.Controls.Add(ServerConnectionCancelAllButton);
            ProjectListConnectionHeader.Controls.Add(SaveChangesConnectionButton);
            ProjectListConnectionHeader.Controls.Add(ServerConnectionProjectChoose);
            ProjectListConnectionHeader.Controls.Add(ServerConnectionProjectList);
            ProjectListConnectionHeader.Location = new Point(0, 264);
            ProjectListConnectionHeader.Margin = new Padding(0);
            ProjectListConnectionHeader.Name = "ProjectListConnectionHeader";
            ProjectListConnectionHeader.Size = new Size(386, 201);
            ProjectListConnectionHeader.TabIndex = 2;
            ProjectListConnectionHeader.TabStop = false;
            ProjectListConnectionHeader.Text = "Проєкти";
            // 
            // ServerConnectionCancelAllButton
            // 
            ServerConnectionCancelAllButton.Location = new Point(18, 151);
            ServerConnectionCancelAllButton.Name = "ServerConnectionCancelAllButton";
            ServerConnectionCancelAllButton.Size = new Size(75, 23);
            ServerConnectionCancelAllButton.TabIndex = 9;
            ServerConnectionCancelAllButton.Text = "Вийти";
            ServerConnectionCancelAllButton.UseVisualStyleBackColor = true;
            // 
            // SaveChangesConnectionButton
            // 
            SaveChangesConnectionButton.Location = new Point(265, 151);
            SaveChangesConnectionButton.Name = "SaveChangesConnectionButton";
            SaveChangesConnectionButton.Size = new Size(75, 23);
            SaveChangesConnectionButton.TabIndex = 8;
            SaveChangesConnectionButton.Text = "Зберегти";
            SaveChangesConnectionButton.UseVisualStyleBackColor = true;
            // 
            // ServerConnectionProjectChoose
            // 
            ServerConnectionProjectChoose.Enabled = false;
            ServerConnectionProjectChoose.Location = new Point(184, 151);
            ServerConnectionProjectChoose.Name = "ServerConnectionProjectChoose";
            ServerConnectionProjectChoose.Size = new Size(75, 23);
            ServerConnectionProjectChoose.TabIndex = 7;
            ServerConnectionProjectChoose.Text = "Вибрати";
            ServerConnectionProjectChoose.UseVisualStyleBackColor = true;
            ServerConnectionProjectChoose.Click += ServerConnectionProjectChoose_Click;
            // 
            // ServerConnectionProjectList
            // 
            ServerConnectionProjectList.Enabled = false;
            ServerConnectionProjectList.FormattingEnabled = true;
            ServerConnectionProjectList.Location = new Point(18, 22);
            ServerConnectionProjectList.Name = "ServerConnectionProjectList";
            ServerConnectionProjectList.Size = new Size(346, 109);
            ServerConnectionProjectList.TabIndex = 0;
            ServerConnectionProjectList.SelectedIndexChanged += ServerConnectionProjectList_SelectedIndexChanged;
            // 
            // ConnectionMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 461);
            Controls.Add(ProjectListConnectionHeader);
            Controls.Add(LoginConnectionHeader);
            Controls.Add(ServerConnectionHeader);
            HelpButton = true;
            MaximizeBox = false;
            MaximumSize = new Size(400, 500);
            MinimizeBox = false;
            MinimumSize = new Size(400, 500);
            Name = "ConnectionMenu";
            Text = "Меню підключення: WorkTracker";
            ServerConnectionHeader.ResumeLayout(false);
            ServerConnectionHeader.PerformLayout();
            LoginConnectionHeader.ResumeLayout(false);
            LoginConnectionHeader.PerformLayout();
            ProjectListConnectionHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox ServerConnectionHeader;
        private GroupBox LoginConnectionHeader;
        private GroupBox ProjectListConnectionHeader;
        private Label ServerConnectionHint2;
        private Button ServerConnectButton;
        private TextBox ServerConnectionInput;
        private TextBox PasswordServerInput;
        private TextBox LoginServerInput;
        private Label PasswordConnectionPointer;
        private Label LoginConnectionPointer;
        private Label ConnectionSessionTimer;
        private Label ConnectionSessionPointer;
        private Button AccountLoginButton;
        private ListBox ServerConnectionProjectList;
        private Button ServerConnectionProjectChoose;
        private Button SaveChangesConnectionButton;
        private Button ServerConnectionChangeServerButton;
        private Label ServerConnectionHint1;
        private Button AccountChangeButton;
        private Button ServerConnectionCancelAllButton;
    }
}