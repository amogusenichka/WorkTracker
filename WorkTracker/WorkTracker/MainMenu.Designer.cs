namespace WorkTracker
{
    partial class MainMenu
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenu));
            MainMenuPanel = new TableLayoutPanel();
            State3 = new Panel();
            StateHint = new Label();
            State2 = new Panel();
            AutoSaveTimerString = new Label();
            StateHintWarning = new PictureBox();
            AutoSavePointer = new Label();
            TasksMenuPanel = new GroupBox();
            TaskCountAmountTotal = new Label();
            TaskCountPercentageWaiting = new Label();
            TaskCountPercentageInProgress = new Label();
            TaskCountPercentageDone = new Label();
            TaskCountAmountWaiting = new Label();
            TaskCountAmountInProgress = new Label();
            TaskCountAmountDone = new Label();
            TaskCountColumnPercentage = new Label();
            TaskCountColumnAmount = new Label();
            TaskCountTotalPointer = new Label();
            TaskCountWaitingPointer = new Label();
            TaskCountInProgressPointer = new Label();
            TaskCountDonePointer = new Label();
            HoursMenuPanel = new GroupBox();
            HoursAmountValue = new Label();
            HoursAmountPointer = new Label();
            HoursRoleBox = new ComboBox();
            HoursRolePointer = new Label();
            Filter4 = new GroupBox();
            TaskStatusFilterBox = new ComboBox();
            TaskStatusFilterPointer = new Label();
            Filter3 = new GroupBox();
            TaskRoleFilterBox = new ComboBox();
            TaskRoleFilterPointer = new Label();
            Filter2 = new GroupBox();
            TaskEmployeeFilterBox = new ComboBox();
            TaskEmployeePointer = new Label();
            Header3 = new GroupBox();
            RealDateHeader = new Label();
            RealDateHeaderPointer = new Label();
            Header2 = new GroupBox();
            LoginHeader = new Label();
            LoginHeaderPointer = new Label();
            MainMenuToolStrip = new ToolStrip();
            ConnectionTool = new ToolStripButton();
            SaveTool = new ToolStripDropDownButton();
            ExportAsSaveOption = new ToolStripMenuItem();
            jsonExportOption = new ToolStripMenuItem();
            bsonExportOption = new ToolStripMenuItem();
            xlsxExportOption = new ToolStripMenuItem();
            csvExportOption = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            SaveChangesSaveOption = new ToolStripMenuItem();
            ViewTool = new ToolStripDropDownButton();
            LoginViewOption = new ToolStripMenuItem();
            RealDateViewOption = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            DeviationViewOption = new ToolStripMenuItem();
            HoursViewOption = new ToolStripMenuItem();
            TasksViewOption = new ToolStripMenuItem();
            CreateTool = new ToolStripDropDownButton();
            CreateProjectCreateOption = new ToolStripMenuItem();
            CreateToolSeparartor = new ToolStripSeparator();
            EditTaskCreateOption = new ToolStripButton();
            EditProjectTool = new ToolStripButton();
            AboutAppTool = new ToolStripButton();
            Header1 = new GroupBox();
            ProjectNameHeader = new Label();
            ProjectNameHeaderPointer = new Label();
            Filter1 = new GroupBox();
            TaskNumberFilterBox = new ComboBox();
            TaskNumberFilterPointer = new Label();
            Filter5 = new GroupBox();
            DateTimeFilterCheck = new CheckBox();
            DateTimeFilterBox = new DateTimePicker();
            TaskDateTimeFilterPointer = new Label();
            ProjectTable = new DataGridView();
            TaskNumber = new DataGridViewTextBoxColumn();
            TaskName = new DataGridViewTextBoxColumn();
            TaskEmployee = new DataGridViewComboBoxColumn();
            TaskRole = new DataGridViewTextBoxColumn();
            TaskPlanStart = new DataGridViewTextBoxColumn();
            TaskPlanEnd = new DataGridViewTextBoxColumn();
            TaskFactStart = new DataGridViewTextBoxColumn();
            TaskFactEnd = new DataGridViewTextBoxColumn();
            TaskStatus = new DataGridViewComboBoxColumn();
            TaskPercentage = new DataGridViewTextBoxColumn();
            TaskCheck = new DataGridViewCheckBoxColumn();
            DeviationMenuPanel = new GroupBox();
            LateFinishViewPointer = new GroupBox();
            LateFinishValue = new Label();
            LateStartViewPointer = new GroupBox();
            LateStartValue = new Label();
            EarlyFinishViewPointer = new GroupBox();
            EarlyFinishValue = new Label();
            EarlyStartViewPointer = new GroupBox();
            EarlyStartValue = new Label();
            State1 = new Panel();
            UnsavedChangesCount = new Label();
            UnsavedChangesPointer = new Label();
            AutoSaveTimer = new System.Windows.Forms.Timer(components);
            StateHintWarningTimer = new System.Windows.Forms.Timer(components);
            MainMenuPanel.SuspendLayout();
            State3.SuspendLayout();
            State2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)StateHintWarning).BeginInit();
            TasksMenuPanel.SuspendLayout();
            HoursMenuPanel.SuspendLayout();
            Filter4.SuspendLayout();
            Filter3.SuspendLayout();
            Filter2.SuspendLayout();
            Header3.SuspendLayout();
            Header2.SuspendLayout();
            MainMenuToolStrip.SuspendLayout();
            Header1.SuspendLayout();
            Filter1.SuspendLayout();
            Filter5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ProjectTable).BeginInit();
            DeviationMenuPanel.SuspendLayout();
            LateFinishViewPointer.SuspendLayout();
            LateStartViewPointer.SuspendLayout();
            EarlyFinishViewPointer.SuspendLayout();
            EarlyStartViewPointer.SuspendLayout();
            State1.SuspendLayout();
            SuspendLayout();
            // 
            // MainMenuPanel
            // 
            resources.ApplyResources(MainMenuPanel, "MainMenuPanel");
            MainMenuPanel.Controls.Add(State3, 4, 5);
            MainMenuPanel.Controls.Add(State2, 2, 5);
            MainMenuPanel.Controls.Add(TasksMenuPanel, 4, 4);
            MainMenuPanel.Controls.Add(HoursMenuPanel, 2, 4);
            MainMenuPanel.Controls.Add(Filter4, 3, 2);
            MainMenuPanel.Controls.Add(Filter3, 2, 2);
            MainMenuPanel.Controls.Add(Filter2, 1, 2);
            MainMenuPanel.Controls.Add(Header3, 4, 1);
            MainMenuPanel.Controls.Add(Header2, 2, 1);
            MainMenuPanel.Controls.Add(MainMenuToolStrip, 0, 0);
            MainMenuPanel.Controls.Add(Header1, 0, 1);
            MainMenuPanel.Controls.Add(Filter1, 0, 2);
            MainMenuPanel.Controls.Add(Filter5, 4, 2);
            MainMenuPanel.Controls.Add(ProjectTable, 0, 3);
            MainMenuPanel.Controls.Add(DeviationMenuPanel, 0, 4);
            MainMenuPanel.Controls.Add(State1, 0, 5);
            MainMenuPanel.Name = "MainMenuPanel";
            // 
            // State3
            // 
            resources.ApplyResources(State3, "State3");
            MainMenuPanel.SetColumnSpan(State3, 2);
            State3.Controls.Add(StateHint);
            State3.Name = "State3";
            // 
            // StateHint
            // 
            resources.ApplyResources(StateHint, "StateHint");
            StateHint.Name = "StateHint";
            // 
            // State2
            // 
            resources.ApplyResources(State2, "State2");
            MainMenuPanel.SetColumnSpan(State2, 2);
            State2.Controls.Add(AutoSaveTimerString);
            State2.Controls.Add(StateHintWarning);
            State2.Controls.Add(AutoSavePointer);
            State2.Name = "State2";
            // 
            // AutoSaveTimerString
            // 
            resources.ApplyResources(AutoSaveTimerString, "AutoSaveTimerString");
            AutoSaveTimerString.Name = "AutoSaveTimerString";
            // 
            // StateHintWarning
            // 
            resources.ApplyResources(StateHintWarning, "StateHintWarning");
            StateHintWarning.Name = "StateHintWarning";
            StateHintWarning.TabStop = false;
            // 
            // AutoSavePointer
            // 
            resources.ApplyResources(AutoSavePointer, "AutoSavePointer");
            AutoSavePointer.Name = "AutoSavePointer";
            // 
            // TasksMenuPanel
            // 
            resources.ApplyResources(TasksMenuPanel, "TasksMenuPanel");
            MainMenuPanel.SetColumnSpan(TasksMenuPanel, 2);
            TasksMenuPanel.Controls.Add(TaskCountAmountTotal);
            TasksMenuPanel.Controls.Add(TaskCountPercentageWaiting);
            TasksMenuPanel.Controls.Add(TaskCountPercentageInProgress);
            TasksMenuPanel.Controls.Add(TaskCountPercentageDone);
            TasksMenuPanel.Controls.Add(TaskCountAmountWaiting);
            TasksMenuPanel.Controls.Add(TaskCountAmountInProgress);
            TasksMenuPanel.Controls.Add(TaskCountAmountDone);
            TasksMenuPanel.Controls.Add(TaskCountColumnPercentage);
            TasksMenuPanel.Controls.Add(TaskCountColumnAmount);
            TasksMenuPanel.Controls.Add(TaskCountTotalPointer);
            TasksMenuPanel.Controls.Add(TaskCountWaitingPointer);
            TasksMenuPanel.Controls.Add(TaskCountInProgressPointer);
            TasksMenuPanel.Controls.Add(TaskCountDonePointer);
            TasksMenuPanel.Name = "TasksMenuPanel";
            TasksMenuPanel.TabStop = false;
            // 
            // TaskCountAmountTotal
            // 
            resources.ApplyResources(TaskCountAmountTotal, "TaskCountAmountTotal");
            TaskCountAmountTotal.Name = "TaskCountAmountTotal";
            // 
            // TaskCountPercentageWaiting
            // 
            resources.ApplyResources(TaskCountPercentageWaiting, "TaskCountPercentageWaiting");
            TaskCountPercentageWaiting.Name = "TaskCountPercentageWaiting";
            // 
            // TaskCountPercentageInProgress
            // 
            resources.ApplyResources(TaskCountPercentageInProgress, "TaskCountPercentageInProgress");
            TaskCountPercentageInProgress.Name = "TaskCountPercentageInProgress";
            // 
            // TaskCountPercentageDone
            // 
            resources.ApplyResources(TaskCountPercentageDone, "TaskCountPercentageDone");
            TaskCountPercentageDone.Name = "TaskCountPercentageDone";
            // 
            // TaskCountAmountWaiting
            // 
            resources.ApplyResources(TaskCountAmountWaiting, "TaskCountAmountWaiting");
            TaskCountAmountWaiting.Name = "TaskCountAmountWaiting";
            // 
            // TaskCountAmountInProgress
            // 
            resources.ApplyResources(TaskCountAmountInProgress, "TaskCountAmountInProgress");
            TaskCountAmountInProgress.Name = "TaskCountAmountInProgress";
            // 
            // TaskCountAmountDone
            // 
            resources.ApplyResources(TaskCountAmountDone, "TaskCountAmountDone");
            TaskCountAmountDone.Name = "TaskCountAmountDone";
            // 
            // TaskCountColumnPercentage
            // 
            resources.ApplyResources(TaskCountColumnPercentage, "TaskCountColumnPercentage");
            TaskCountColumnPercentage.Name = "TaskCountColumnPercentage";
            // 
            // TaskCountColumnAmount
            // 
            resources.ApplyResources(TaskCountColumnAmount, "TaskCountColumnAmount");
            TaskCountColumnAmount.Name = "TaskCountColumnAmount";
            // 
            // TaskCountTotalPointer
            // 
            resources.ApplyResources(TaskCountTotalPointer, "TaskCountTotalPointer");
            TaskCountTotalPointer.Name = "TaskCountTotalPointer";
            // 
            // TaskCountWaitingPointer
            // 
            resources.ApplyResources(TaskCountWaitingPointer, "TaskCountWaitingPointer");
            TaskCountWaitingPointer.Name = "TaskCountWaitingPointer";
            // 
            // TaskCountInProgressPointer
            // 
            resources.ApplyResources(TaskCountInProgressPointer, "TaskCountInProgressPointer");
            TaskCountInProgressPointer.Name = "TaskCountInProgressPointer";
            // 
            // TaskCountDonePointer
            // 
            resources.ApplyResources(TaskCountDonePointer, "TaskCountDonePointer");
            TaskCountDonePointer.Name = "TaskCountDonePointer";
            // 
            // HoursMenuPanel
            // 
            resources.ApplyResources(HoursMenuPanel, "HoursMenuPanel");
            MainMenuPanel.SetColumnSpan(HoursMenuPanel, 2);
            HoursMenuPanel.Controls.Add(HoursAmountValue);
            HoursMenuPanel.Controls.Add(HoursAmountPointer);
            HoursMenuPanel.Controls.Add(HoursRoleBox);
            HoursMenuPanel.Controls.Add(HoursRolePointer);
            HoursMenuPanel.Name = "HoursMenuPanel";
            HoursMenuPanel.TabStop = false;
            // 
            // HoursAmountValue
            // 
            resources.ApplyResources(HoursAmountValue, "HoursAmountValue");
            HoursAmountValue.Name = "HoursAmountValue";
            // 
            // HoursAmountPointer
            // 
            resources.ApplyResources(HoursAmountPointer, "HoursAmountPointer");
            HoursAmountPointer.Name = "HoursAmountPointer";
            // 
            // HoursRoleBox
            // 
            resources.ApplyResources(HoursRoleBox, "HoursRoleBox");
            HoursRoleBox.FormattingEnabled = true;
            HoursRoleBox.Name = "HoursRoleBox";
            // 
            // HoursRolePointer
            // 
            resources.ApplyResources(HoursRolePointer, "HoursRolePointer");
            HoursRolePointer.Name = "HoursRolePointer";
            // 
            // Filter4
            // 
            resources.ApplyResources(Filter4, "Filter4");
            Filter4.Controls.Add(TaskStatusFilterBox);
            Filter4.Controls.Add(TaskStatusFilterPointer);
            Filter4.Name = "Filter4";
            Filter4.TabStop = false;
            // 
            // TaskStatusFilterBox
            // 
            resources.ApplyResources(TaskStatusFilterBox, "TaskStatusFilterBox");
            TaskStatusFilterBox.FormattingEnabled = true;
            TaskStatusFilterBox.Name = "TaskStatusFilterBox";
            // 
            // TaskStatusFilterPointer
            // 
            resources.ApplyResources(TaskStatusFilterPointer, "TaskStatusFilterPointer");
            TaskStatusFilterPointer.Name = "TaskStatusFilterPointer";
            // 
            // Filter3
            // 
            resources.ApplyResources(Filter3, "Filter3");
            Filter3.Controls.Add(TaskRoleFilterBox);
            Filter3.Controls.Add(TaskRoleFilterPointer);
            Filter3.Name = "Filter3";
            Filter3.TabStop = false;
            // 
            // TaskRoleFilterBox
            // 
            resources.ApplyResources(TaskRoleFilterBox, "TaskRoleFilterBox");
            TaskRoleFilterBox.FormattingEnabled = true;
            TaskRoleFilterBox.Name = "TaskRoleFilterBox";
            // 
            // TaskRoleFilterPointer
            // 
            resources.ApplyResources(TaskRoleFilterPointer, "TaskRoleFilterPointer");
            TaskRoleFilterPointer.Name = "TaskRoleFilterPointer";
            // 
            // Filter2
            // 
            resources.ApplyResources(Filter2, "Filter2");
            Filter2.Controls.Add(TaskEmployeeFilterBox);
            Filter2.Controls.Add(TaskEmployeePointer);
            Filter2.Name = "Filter2";
            Filter2.TabStop = false;
            // 
            // TaskEmployeeFilterBox
            // 
            resources.ApplyResources(TaskEmployeeFilterBox, "TaskEmployeeFilterBox");
            TaskEmployeeFilterBox.FormattingEnabled = true;
            TaskEmployeeFilterBox.Name = "TaskEmployeeFilterBox";
            // 
            // TaskEmployeePointer
            // 
            resources.ApplyResources(TaskEmployeePointer, "TaskEmployeePointer");
            TaskEmployeePointer.Name = "TaskEmployeePointer";
            // 
            // Header3
            // 
            resources.ApplyResources(Header3, "Header3");
            MainMenuPanel.SetColumnSpan(Header3, 2);
            Header3.Controls.Add(RealDateHeader);
            Header3.Controls.Add(RealDateHeaderPointer);
            Header3.Name = "Header3";
            Header3.TabStop = false;
            // 
            // RealDateHeader
            // 
            resources.ApplyResources(RealDateHeader, "RealDateHeader");
            RealDateHeader.AutoEllipsis = true;
            RealDateHeader.Name = "RealDateHeader";
            // 
            // RealDateHeaderPointer
            // 
            resources.ApplyResources(RealDateHeaderPointer, "RealDateHeaderPointer");
            RealDateHeaderPointer.Name = "RealDateHeaderPointer";
            // 
            // Header2
            // 
            resources.ApplyResources(Header2, "Header2");
            MainMenuPanel.SetColumnSpan(Header2, 2);
            Header2.Controls.Add(LoginHeader);
            Header2.Controls.Add(LoginHeaderPointer);
            Header2.Name = "Header2";
            Header2.TabStop = false;
            // 
            // LoginHeader
            // 
            resources.ApplyResources(LoginHeader, "LoginHeader");
            LoginHeader.AutoEllipsis = true;
            LoginHeader.Name = "LoginHeader";
            // 
            // LoginHeaderPointer
            // 
            resources.ApplyResources(LoginHeaderPointer, "LoginHeaderPointer");
            LoginHeaderPointer.Name = "LoginHeaderPointer";
            // 
            // MainMenuToolStrip
            // 
            resources.ApplyResources(MainMenuToolStrip, "MainMenuToolStrip");
            MainMenuPanel.SetColumnSpan(MainMenuToolStrip, 6);
            MainMenuToolStrip.ImageScalingSize = new Size(24, 24);
            MainMenuToolStrip.Items.AddRange(new ToolStripItem[] { ConnectionTool, SaveTool, ViewTool, CreateTool, EditProjectTool, AboutAppTool });
            MainMenuToolStrip.Name = "MainMenuToolStrip";
            // 
            // ConnectionTool
            // 
            resources.ApplyResources(ConnectionTool, "ConnectionTool");
            ConnectionTool.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ConnectionTool.Name = "ConnectionTool";
            // 
            // SaveTool
            // 
            resources.ApplyResources(SaveTool, "SaveTool");
            SaveTool.DisplayStyle = ToolStripItemDisplayStyle.Image;
            SaveTool.DropDownItems.AddRange(new ToolStripItem[] { ExportAsSaveOption, toolStripSeparator1, SaveChangesSaveOption });
            SaveTool.Name = "SaveTool";
            // 
            // ExportAsSaveOption
            // 
            resources.ApplyResources(ExportAsSaveOption, "ExportAsSaveOption");
            ExportAsSaveOption.DropDownItems.AddRange(new ToolStripItem[] { jsonExportOption, bsonExportOption, xlsxExportOption, csvExportOption });
            ExportAsSaveOption.Name = "ExportAsSaveOption";
            // 
            // jsonExportOption
            // 
            resources.ApplyResources(jsonExportOption, "jsonExportOption");
            jsonExportOption.Name = "jsonExportOption";
            // 
            // bsonExportOption
            // 
            resources.ApplyResources(bsonExportOption, "bsonExportOption");
            bsonExportOption.Name = "bsonExportOption";
            // 
            // xlsxExportOption
            // 
            resources.ApplyResources(xlsxExportOption, "xlsxExportOption");
            xlsxExportOption.Name = "xlsxExportOption";
            // 
            // csvExportOption
            // 
            resources.ApplyResources(csvExportOption, "csvExportOption");
            csvExportOption.Name = "csvExportOption";
            // 
            // toolStripSeparator1
            // 
            resources.ApplyResources(toolStripSeparator1, "toolStripSeparator1");
            toolStripSeparator1.Name = "toolStripSeparator1";
            // 
            // SaveChangesSaveOption
            // 
            resources.ApplyResources(SaveChangesSaveOption, "SaveChangesSaveOption");
            SaveChangesSaveOption.Name = "SaveChangesSaveOption";
            // 
            // ViewTool
            // 
            resources.ApplyResources(ViewTool, "ViewTool");
            ViewTool.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ViewTool.DropDownItems.AddRange(new ToolStripItem[] { LoginViewOption, RealDateViewOption, toolStripSeparator2, DeviationViewOption, HoursViewOption, TasksViewOption });
            ViewTool.Name = "ViewTool";
            // 
            // LoginViewOption
            // 
            resources.ApplyResources(LoginViewOption, "LoginViewOption");
            LoginViewOption.Name = "LoginViewOption";
            // 
            // RealDateViewOption
            // 
            resources.ApplyResources(RealDateViewOption, "RealDateViewOption");
            RealDateViewOption.Name = "RealDateViewOption";
            // 
            // toolStripSeparator2
            // 
            resources.ApplyResources(toolStripSeparator2, "toolStripSeparator2");
            toolStripSeparator2.Name = "toolStripSeparator2";
            // 
            // DeviationViewOption
            // 
            resources.ApplyResources(DeviationViewOption, "DeviationViewOption");
            DeviationViewOption.Name = "DeviationViewOption";
            // 
            // HoursViewOption
            // 
            resources.ApplyResources(HoursViewOption, "HoursViewOption");
            HoursViewOption.Name = "HoursViewOption";
            // 
            // TasksViewOption
            // 
            resources.ApplyResources(TasksViewOption, "TasksViewOption");
            TasksViewOption.Name = "TasksViewOption";
            // 
            // CreateTool
            // 
            resources.ApplyResources(CreateTool, "CreateTool");
            CreateTool.DisplayStyle = ToolStripItemDisplayStyle.Image;
            CreateTool.DropDownItems.AddRange(new ToolStripItem[] { CreateProjectCreateOption, CreateToolSeparartor, EditTaskCreateOption });
            CreateTool.Name = "CreateTool";
            // 
            // CreateProjectCreateOption
            // 
            resources.ApplyResources(CreateProjectCreateOption, "CreateProjectCreateOption");
            CreateProjectCreateOption.Name = "CreateProjectCreateOption";
            CreateProjectCreateOption.Click += CreateProjectCreateOption_Click;
            // 
            // CreateToolSeparartor
            // 
            resources.ApplyResources(CreateToolSeparartor, "CreateToolSeparartor");
            CreateToolSeparartor.Name = "CreateToolSeparartor";
            // 
            // EditTaskCreateOption
            // 
            resources.ApplyResources(EditTaskCreateOption, "EditTaskCreateOption");
            EditTaskCreateOption.CheckOnClick = true;
            EditTaskCreateOption.Name = "EditTaskCreateOption";
            // 
            // EditProjectTool
            // 
            resources.ApplyResources(EditProjectTool, "EditProjectTool");
            EditProjectTool.DisplayStyle = ToolStripItemDisplayStyle.Image;
            EditProjectTool.Name = "EditProjectTool";
            // 
            // AboutAppTool
            // 
            resources.ApplyResources(AboutAppTool, "AboutAppTool");
            AboutAppTool.DisplayStyle = ToolStripItemDisplayStyle.Image;
            AboutAppTool.Name = "AboutAppTool";
            // 
            // Header1
            // 
            resources.ApplyResources(Header1, "Header1");
            MainMenuPanel.SetColumnSpan(Header1, 2);
            Header1.Controls.Add(ProjectNameHeader);
            Header1.Controls.Add(ProjectNameHeaderPointer);
            Header1.Name = "Header1";
            Header1.TabStop = false;
            // 
            // ProjectNameHeader
            // 
            resources.ApplyResources(ProjectNameHeader, "ProjectNameHeader");
            ProjectNameHeader.AutoEllipsis = true;
            ProjectNameHeader.Name = "ProjectNameHeader";
            // 
            // ProjectNameHeaderPointer
            // 
            resources.ApplyResources(ProjectNameHeaderPointer, "ProjectNameHeaderPointer");
            ProjectNameHeaderPointer.Name = "ProjectNameHeaderPointer";
            // 
            // Filter1
            // 
            resources.ApplyResources(Filter1, "Filter1");
            Filter1.Controls.Add(TaskNumberFilterBox);
            Filter1.Controls.Add(TaskNumberFilterPointer);
            Filter1.Name = "Filter1";
            Filter1.TabStop = false;
            // 
            // TaskNumberFilterBox
            // 
            resources.ApplyResources(TaskNumberFilterBox, "TaskNumberFilterBox");
            TaskNumberFilterBox.FormattingEnabled = true;
            TaskNumberFilterBox.Name = "TaskNumberFilterBox";
            // 
            // TaskNumberFilterPointer
            // 
            resources.ApplyResources(TaskNumberFilterPointer, "TaskNumberFilterPointer");
            TaskNumberFilterPointer.Name = "TaskNumberFilterPointer";
            // 
            // Filter5
            // 
            resources.ApplyResources(Filter5, "Filter5");
            MainMenuPanel.SetColumnSpan(Filter5, 2);
            Filter5.Controls.Add(DateTimeFilterCheck);
            Filter5.Controls.Add(DateTimeFilterBox);
            Filter5.Controls.Add(TaskDateTimeFilterPointer);
            Filter5.Name = "Filter5";
            Filter5.TabStop = false;
            // 
            // DateTimeFilterCheck
            // 
            resources.ApplyResources(DateTimeFilterCheck, "DateTimeFilterCheck");
            DateTimeFilterCheck.Name = "DateTimeFilterCheck";
            DateTimeFilterCheck.UseVisualStyleBackColor = true;
            // 
            // DateTimeFilterBox
            // 
            resources.ApplyResources(DateTimeFilterBox, "DateTimeFilterBox");
            DateTimeFilterBox.Name = "DateTimeFilterBox";
            // 
            // TaskDateTimeFilterPointer
            // 
            resources.ApplyResources(TaskDateTimeFilterPointer, "TaskDateTimeFilterPointer");
            TaskDateTimeFilterPointer.Name = "TaskDateTimeFilterPointer";
            // 
            // ProjectTable
            // 
            resources.ApplyResources(ProjectTable, "ProjectTable");
            ProjectTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ProjectTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ProjectTable.Columns.AddRange(new DataGridViewColumn[] { TaskNumber, TaskName, TaskEmployee, TaskRole, TaskPlanStart, TaskPlanEnd, TaskFactStart, TaskFactEnd, TaskStatus, TaskPercentage, TaskCheck });
            MainMenuPanel.SetColumnSpan(ProjectTable, 6);
            ProjectTable.Name = "ProjectTable";
            ProjectTable.RowHeadersVisible = false;
            // 
            // TaskNumber
            // 
            TaskNumber.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            resources.ApplyResources(TaskNumber, "TaskNumber");
            TaskNumber.Name = "TaskNumber";
            // 
            // TaskName
            // 
            resources.ApplyResources(TaskName, "TaskName");
            TaskName.Name = "TaskName";
            // 
            // TaskEmployee
            // 
            resources.ApplyResources(TaskEmployee, "TaskEmployee");
            TaskEmployee.Name = "TaskEmployee";
            TaskEmployee.Resizable = DataGridViewTriState.True;
            TaskEmployee.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // TaskRole
            // 
            resources.ApplyResources(TaskRole, "TaskRole");
            TaskRole.Name = "TaskRole";
            TaskRole.Resizable = DataGridViewTriState.True;
            // 
            // TaskPlanStart
            // 
            resources.ApplyResources(TaskPlanStart, "TaskPlanStart");
            TaskPlanStart.Name = "TaskPlanStart";
            // 
            // TaskPlanEnd
            // 
            resources.ApplyResources(TaskPlanEnd, "TaskPlanEnd");
            TaskPlanEnd.Name = "TaskPlanEnd";
            // 
            // TaskFactStart
            // 
            resources.ApplyResources(TaskFactStart, "TaskFactStart");
            TaskFactStart.Name = "TaskFactStart";
            // 
            // TaskFactEnd
            // 
            resources.ApplyResources(TaskFactEnd, "TaskFactEnd");
            TaskFactEnd.Name = "TaskFactEnd";
            // 
            // TaskStatus
            // 
            resources.ApplyResources(TaskStatus, "TaskStatus");
            TaskStatus.Items.AddRange(new object[] { "Завершено", "У процесі", "Очікує" });
            TaskStatus.Name = "TaskStatus";
            TaskStatus.Resizable = DataGridViewTriState.True;
            TaskStatus.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // TaskPercentage
            // 
            TaskPercentage.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            resources.ApplyResources(TaskPercentage, "TaskPercentage");
            TaskPercentage.Name = "TaskPercentage";
            // 
            // TaskCheck
            // 
            resources.ApplyResources(TaskCheck, "TaskCheck");
            TaskCheck.Name = "TaskCheck";
            // 
            // DeviationMenuPanel
            // 
            resources.ApplyResources(DeviationMenuPanel, "DeviationMenuPanel");
            MainMenuPanel.SetColumnSpan(DeviationMenuPanel, 2);
            DeviationMenuPanel.Controls.Add(LateFinishViewPointer);
            DeviationMenuPanel.Controls.Add(LateStartViewPointer);
            DeviationMenuPanel.Controls.Add(EarlyFinishViewPointer);
            DeviationMenuPanel.Controls.Add(EarlyStartViewPointer);
            DeviationMenuPanel.Name = "DeviationMenuPanel";
            DeviationMenuPanel.TabStop = false;
            // 
            // LateFinishViewPointer
            // 
            resources.ApplyResources(LateFinishViewPointer, "LateFinishViewPointer");
            LateFinishViewPointer.Controls.Add(LateFinishValue);
            LateFinishViewPointer.Name = "LateFinishViewPointer";
            LateFinishViewPointer.TabStop = false;
            // 
            // LateFinishValue
            // 
            resources.ApplyResources(LateFinishValue, "LateFinishValue");
            LateFinishValue.BackColor = SystemColors.Control;
            LateFinishValue.ForeColor = Color.FromArgb(192, 0, 0);
            LateFinishValue.Name = "LateFinishValue";
            // 
            // LateStartViewPointer
            // 
            resources.ApplyResources(LateStartViewPointer, "LateStartViewPointer");
            LateStartViewPointer.Controls.Add(LateStartValue);
            LateStartViewPointer.Name = "LateStartViewPointer";
            LateStartViewPointer.TabStop = false;
            // 
            // LateStartValue
            // 
            resources.ApplyResources(LateStartValue, "LateStartValue");
            LateStartValue.BackColor = SystemColors.Control;
            LateStartValue.ForeColor = Color.FromArgb(192, 0, 0);
            LateStartValue.Name = "LateStartValue";
            // 
            // EarlyFinishViewPointer
            // 
            resources.ApplyResources(EarlyFinishViewPointer, "EarlyFinishViewPointer");
            EarlyFinishViewPointer.Controls.Add(EarlyFinishValue);
            EarlyFinishViewPointer.Name = "EarlyFinishViewPointer";
            EarlyFinishViewPointer.TabStop = false;
            // 
            // EarlyFinishValue
            // 
            resources.ApplyResources(EarlyFinishValue, "EarlyFinishValue");
            EarlyFinishValue.BackColor = SystemColors.Control;
            EarlyFinishValue.ForeColor = Color.FromArgb(0, 192, 0);
            EarlyFinishValue.Name = "EarlyFinishValue";
            // 
            // EarlyStartViewPointer
            // 
            resources.ApplyResources(EarlyStartViewPointer, "EarlyStartViewPointer");
            EarlyStartViewPointer.Controls.Add(EarlyStartValue);
            EarlyStartViewPointer.Name = "EarlyStartViewPointer";
            EarlyStartViewPointer.TabStop = false;
            // 
            // EarlyStartValue
            // 
            resources.ApplyResources(EarlyStartValue, "EarlyStartValue");
            EarlyStartValue.BackColor = SystemColors.Control;
            EarlyStartValue.ForeColor = Color.FromArgb(0, 192, 0);
            EarlyStartValue.Name = "EarlyStartValue";
            // 
            // State1
            // 
            resources.ApplyResources(State1, "State1");
            MainMenuPanel.SetColumnSpan(State1, 2);
            State1.Controls.Add(UnsavedChangesCount);
            State1.Controls.Add(UnsavedChangesPointer);
            State1.Name = "State1";
            // 
            // UnsavedChangesCount
            // 
            resources.ApplyResources(UnsavedChangesCount, "UnsavedChangesCount");
            UnsavedChangesCount.Name = "UnsavedChangesCount";
            // 
            // UnsavedChangesPointer
            // 
            resources.ApplyResources(UnsavedChangesPointer, "UnsavedChangesPointer");
            UnsavedChangesPointer.Name = "UnsavedChangesPointer";
            // 
            // AutoSaveTimer
            // 
            AutoSaveTimer.Enabled = true;
            AutoSaveTimer.Interval = 1000;
            // 
            // StateHintWarningTimer
            // 
            StateHintWarningTimer.Interval = 400;
            StateHintWarningTimer.Tick += StateHintWarningTimer_Tick;
            // 
            // MainMenu
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.None;
            Controls.Add(MainMenuPanel);
            Name = "MainMenu";
            MainMenuPanel.ResumeLayout(false);
            MainMenuPanel.PerformLayout();
            State3.ResumeLayout(false);
            State2.ResumeLayout(false);
            State2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)StateHintWarning).EndInit();
            TasksMenuPanel.ResumeLayout(false);
            TasksMenuPanel.PerformLayout();
            HoursMenuPanel.ResumeLayout(false);
            HoursMenuPanel.PerformLayout();
            Filter4.ResumeLayout(false);
            Filter4.PerformLayout();
            Filter3.ResumeLayout(false);
            Filter3.PerformLayout();
            Filter2.ResumeLayout(false);
            Filter2.PerformLayout();
            Header3.ResumeLayout(false);
            Header3.PerformLayout();
            Header2.ResumeLayout(false);
            Header2.PerformLayout();
            MainMenuToolStrip.ResumeLayout(false);
            MainMenuToolStrip.PerformLayout();
            Header1.ResumeLayout(false);
            Header1.PerformLayout();
            Filter1.ResumeLayout(false);
            Filter1.PerformLayout();
            Filter5.ResumeLayout(false);
            Filter5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ProjectTable).EndInit();
            DeviationMenuPanel.ResumeLayout(false);
            LateFinishViewPointer.ResumeLayout(false);
            LateFinishViewPointer.PerformLayout();
            LateStartViewPointer.ResumeLayout(false);
            LateStartViewPointer.PerformLayout();
            EarlyFinishViewPointer.ResumeLayout(false);
            EarlyFinishViewPointer.PerformLayout();
            EarlyStartViewPointer.ResumeLayout(false);
            EarlyStartViewPointer.PerformLayout();
            State1.ResumeLayout(false);
            State1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private TableLayoutPanel MainMenuPanel;
        private ToolStrip MainMenuToolStrip;
        private ToolStripButton ConnectionTool;
        private ToolStripDropDownButton SaveTool;
        private ToolStripMenuItem ExportAsSaveOption;
        private ToolStripMenuItem jsonExportOption;
        private ToolStripMenuItem bsonExportOption;
        private ToolStripMenuItem xlsxExportOption;
        private ToolStripMenuItem csvExportOption;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem SaveChangesSaveOption;
        private ToolStripDropDownButton CreateTool;
        private ToolStripMenuItem CreateProjectCreateOption;
        private ToolStripButton EditTaskCreateOption;
        private ToolStripDropDownButton ViewTool;
        private ToolStripMenuItem LoginViewOption;
        private ToolStripMenuItem RealDateViewOption;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem DeviationViewOption;
        private ToolStripMenuItem HoursViewOption;
        private ToolStripMenuItem TasksViewOption;
        private ToolStripButton EditProjectTool;
        private ToolStripButton AboutAppTool;
        private GroupBox Header3;
        private Label RealDateHeaderPointer;
        private GroupBox Header2;
        private Label LoginHeader;
        private Label LoginHeaderPointer;
        private GroupBox Header1;
        private Label ProjectNameHeader;
        private Label ProjectNameHeaderPointer;
        private Label RealDateHeader;
        private GroupBox Filter4;
        private GroupBox Filter3;
        private GroupBox Filter2;
        private GroupBox Filter1;
        private GroupBox Filter5;
        private Label TaskNumberFilterPointer;
        private ComboBox TaskRoleFilterBox;
        private Label TaskRoleFilterPointer;
        private ComboBox TaskEmployeeFilterBox;
        private Label TaskEmployeePointer;
        private ComboBox TaskNumberFilterBox;
        private ComboBox TaskStatusFilterBox;
        private Label TaskStatusFilterPointer;
        private DateTimePicker DateTimeFilterBox;
        private Label TaskDateTimeFilterPointer;
        private DataGridView ProjectTable;
        private GroupBox DeviationMenuPanel;
        private GroupBox TasksMenuPanel;
        private GroupBox HoursMenuPanel;
        private Panel State2;
        private Panel State1;
        private Label UnsavedChangesPointer;
        private Label UnsavedChangesCount;
        private Panel State3;
        private Label StateHint;
        private Label AutoSavePointer;
        private GroupBox LateFinishViewPointer;
        private GroupBox LateStartViewPointer;
        private GroupBox EarlyFinishViewPointer;
        private GroupBox EarlyStartViewPointer;
        private Label LateFinishValue;
        private Label LateStartValue;
        private Label EarlyFinishValue;
        private Label EarlyStartValue;
        private Label HoursRolePointer;
        private ComboBox HoursRoleBox;
        private Label HoursAmountValue;
        private Label HoursAmountPointer;
        private Label TaskCountTotalPointer;
        private Label TaskCountWaitingPointer;
        private Label TaskCountInProgressPointer;
        private Label TaskCountDonePointer;
        private Label TaskCountColumnPercentage;
        private Label TaskCountColumnAmount;
        private Label TaskCountPercentageWaiting;
        private Label TaskCountPercentageInProgress;
        private Label TaskCountPercentageDone;
        private Label TaskCountAmountWaiting;
        private Label TaskCountAmountInProgress;
        private Label TaskCountAmountDone;
        private Label TaskCountAmountTotal;
        private ToolStripSeparator CreateToolSeparartor;
        private System.Windows.Forms.Timer AutoSaveTimer;
        private DataGridViewTextBoxColumn TaskNumber;
        private DataGridViewTextBoxColumn TaskName;
        private DataGridViewComboBoxColumn TaskEmployee;
        private DataGridViewTextBoxColumn TaskRole;
        private DataGridViewTextBoxColumn TaskPlanStart;
        private DataGridViewTextBoxColumn TaskPlanEnd;
        private DataGridViewTextBoxColumn TaskFactStart;
        private DataGridViewTextBoxColumn TaskFactEnd;
        private DataGridViewComboBoxColumn TaskStatus;
        private DataGridViewTextBoxColumn TaskPercentage;
        private DataGridViewCheckBoxColumn TaskCheck;
        private Label AutoSaveTimerString;
        private PictureBox StateHintWarning;
        private System.Windows.Forms.Timer StateHintWarningTimer;
        private CheckBox DateTimeFilterCheck;
    }
}