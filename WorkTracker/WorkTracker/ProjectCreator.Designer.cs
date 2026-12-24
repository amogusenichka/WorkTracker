namespace WorkTracker
{
    partial class ProjectCreator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProjectCreator));
            ProjectCreatorBaseInfo = new GroupBox();
            ProjectCreatorProjectResponsibleInput = new ComboBox();
            ProjectCreatorProjectNameInput = new TextBox();
            ProjectCreatorProjectEmployeePointer = new Label();
            ProjectCreatorProjectNamePointer = new Label();
            ProjectCreatorStructureInfo = new GroupBox();
            ProjectCreatorStructureLinearCheck = new CheckBox();
            ProjectCreatorStructureSecureCheck = new CheckBox();
            ProjectCreatorEmployeeInfo = new GroupBox();
            ProjectCreatorEmployeeInput = new ComboBox();
            ProjectCreatorEmployeesChosenList = new DataGridView();
            ProjectCreatorEmployeesList = new DataGridView();
            ProjectCreatorEmployeesRemoveButton = new Button();
            ProjectCreatorEmployeesAddButton = new Button();
            ProjectCreatorEmployeesSearchPointer = new Label();
            ProjectCreatorVariablesInfo = new GroupBox();
            ProjectCreatorVariablesSubtasksLimitInput = new NumericUpDown();
            ProjectCreatorVariablesTasksLimitInput = new NumericUpDown();
            ProjectCreatorVariablesLimitTasksCheck = new CheckBox();
            ProjectCreatorVariablesDynamicDatesCheck = new CheckBox();
            ProjectCreatorCreateButton = new Button();
            ProjectCreatorVariablesLimitSubtasksPointer = new Label();
            ProjectCreatorVariablesLimitTasksPointer = new Label();
            ProjectCreatorVariablesDateTimeEnd = new DateTimePicker();
            ProjectCreatorVariablesDateTimeStart = new DateTimePicker();
            ProjectCreatorVariablesSeparator = new Label();
            ProjectCreatorVariablesDatePointer = new Label();
            ProjectCreatorBaseInfo.SuspendLayout();
            ProjectCreatorStructureInfo.SuspendLayout();
            ProjectCreatorEmployeeInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ProjectCreatorEmployeesChosenList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ProjectCreatorEmployeesList).BeginInit();
            ProjectCreatorVariablesInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ProjectCreatorVariablesSubtasksLimitInput).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ProjectCreatorVariablesTasksLimitInput).BeginInit();
            SuspendLayout();
            // 
            // ProjectCreatorBaseInfo
            // 
            resources.ApplyResources(ProjectCreatorBaseInfo, "ProjectCreatorBaseInfo");
            ProjectCreatorBaseInfo.Controls.Add(ProjectCreatorProjectResponsibleInput);
            ProjectCreatorBaseInfo.Controls.Add(ProjectCreatorProjectNameInput);
            ProjectCreatorBaseInfo.Controls.Add(ProjectCreatorProjectEmployeePointer);
            ProjectCreatorBaseInfo.Controls.Add(ProjectCreatorProjectNamePointer);
            ProjectCreatorBaseInfo.Name = "ProjectCreatorBaseInfo";
            ProjectCreatorBaseInfo.TabStop = false;
            // 
            // ProjectCreatorProjectResponsibleInput
            // 
            resources.ApplyResources(ProjectCreatorProjectResponsibleInput, "ProjectCreatorProjectResponsibleInput");
            ProjectCreatorProjectResponsibleInput.FormattingEnabled = true;
            ProjectCreatorProjectResponsibleInput.Name = "ProjectCreatorProjectResponsibleInput";
            // 
            // ProjectCreatorProjectNameInput
            // 
            resources.ApplyResources(ProjectCreatorProjectNameInput, "ProjectCreatorProjectNameInput");
            ProjectCreatorProjectNameInput.Name = "ProjectCreatorProjectNameInput";
            // 
            // ProjectCreatorProjectEmployeePointer
            // 
            resources.ApplyResources(ProjectCreatorProjectEmployeePointer, "ProjectCreatorProjectEmployeePointer");
            ProjectCreatorProjectEmployeePointer.Name = "ProjectCreatorProjectEmployeePointer";
            // 
            // ProjectCreatorProjectNamePointer
            // 
            resources.ApplyResources(ProjectCreatorProjectNamePointer, "ProjectCreatorProjectNamePointer");
            ProjectCreatorProjectNamePointer.Name = "ProjectCreatorProjectNamePointer";
            // 
            // ProjectCreatorStructureInfo
            // 
            resources.ApplyResources(ProjectCreatorStructureInfo, "ProjectCreatorStructureInfo");
            ProjectCreatorStructureInfo.Controls.Add(ProjectCreatorStructureLinearCheck);
            ProjectCreatorStructureInfo.Controls.Add(ProjectCreatorStructureSecureCheck);
            ProjectCreatorStructureInfo.Name = "ProjectCreatorStructureInfo";
            ProjectCreatorStructureInfo.TabStop = false;
            // 
            // ProjectCreatorStructureLinearCheck
            // 
            resources.ApplyResources(ProjectCreatorStructureLinearCheck, "ProjectCreatorStructureLinearCheck");
            ProjectCreatorStructureLinearCheck.Name = "ProjectCreatorStructureLinearCheck";
            ProjectCreatorStructureLinearCheck.UseVisualStyleBackColor = true;
            // 
            // ProjectCreatorStructureSecureCheck
            // 
            resources.ApplyResources(ProjectCreatorStructureSecureCheck, "ProjectCreatorStructureSecureCheck");
            ProjectCreatorStructureSecureCheck.Name = "ProjectCreatorStructureSecureCheck";
            ProjectCreatorStructureSecureCheck.UseVisualStyleBackColor = true;
            // 
            // ProjectCreatorEmployeeInfo
            // 
            resources.ApplyResources(ProjectCreatorEmployeeInfo, "ProjectCreatorEmployeeInfo");
            ProjectCreatorEmployeeInfo.Controls.Add(ProjectCreatorEmployeeInput);
            ProjectCreatorEmployeeInfo.Controls.Add(ProjectCreatorEmployeesChosenList);
            ProjectCreatorEmployeeInfo.Controls.Add(ProjectCreatorEmployeesList);
            ProjectCreatorEmployeeInfo.Controls.Add(ProjectCreatorEmployeesRemoveButton);
            ProjectCreatorEmployeeInfo.Controls.Add(ProjectCreatorEmployeesAddButton);
            ProjectCreatorEmployeeInfo.Controls.Add(ProjectCreatorEmployeesSearchPointer);
            ProjectCreatorEmployeeInfo.Name = "ProjectCreatorEmployeeInfo";
            ProjectCreatorEmployeeInfo.TabStop = false;
            // 
            // ProjectCreatorEmployeeInput
            // 
            resources.ApplyResources(ProjectCreatorEmployeeInput, "ProjectCreatorEmployeeInput");
            ProjectCreatorEmployeeInput.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            ProjectCreatorEmployeeInput.AutoCompleteSource = AutoCompleteSource.ListItems;
            ProjectCreatorEmployeeInput.FormattingEnabled = true;
            ProjectCreatorEmployeeInput.Name = "ProjectCreatorEmployeeInput";
            // 
            // ProjectCreatorEmployeesChosenList
            // 
            resources.ApplyResources(ProjectCreatorEmployeesChosenList, "ProjectCreatorEmployeesChosenList");
            ProjectCreatorEmployeesChosenList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ProjectCreatorEmployeesChosenList.Name = "ProjectCreatorEmployeesChosenList";
            // 
            // ProjectCreatorEmployeesList
            // 
            resources.ApplyResources(ProjectCreatorEmployeesList, "ProjectCreatorEmployeesList");
            ProjectCreatorEmployeesList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ProjectCreatorEmployeesList.Name = "ProjectCreatorEmployeesList";
            // 
            // ProjectCreatorEmployeesRemoveButton
            // 
            resources.ApplyResources(ProjectCreatorEmployeesRemoveButton, "ProjectCreatorEmployeesRemoveButton");
            ProjectCreatorEmployeesRemoveButton.Name = "ProjectCreatorEmployeesRemoveButton";
            ProjectCreatorEmployeesRemoveButton.UseVisualStyleBackColor = true;
            // 
            // ProjectCreatorEmployeesAddButton
            // 
            resources.ApplyResources(ProjectCreatorEmployeesAddButton, "ProjectCreatorEmployeesAddButton");
            ProjectCreatorEmployeesAddButton.Name = "ProjectCreatorEmployeesAddButton";
            ProjectCreatorEmployeesAddButton.UseVisualStyleBackColor = true;
            // 
            // ProjectCreatorEmployeesSearchPointer
            // 
            resources.ApplyResources(ProjectCreatorEmployeesSearchPointer, "ProjectCreatorEmployeesSearchPointer");
            ProjectCreatorEmployeesSearchPointer.Name = "ProjectCreatorEmployeesSearchPointer";
            // 
            // ProjectCreatorVariablesInfo
            // 
            resources.ApplyResources(ProjectCreatorVariablesInfo, "ProjectCreatorVariablesInfo");
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorVariablesSubtasksLimitInput);
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorVariablesTasksLimitInput);
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorVariablesLimitTasksCheck);
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorVariablesDynamicDatesCheck);
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorCreateButton);
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorVariablesLimitSubtasksPointer);
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorVariablesLimitTasksPointer);
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorVariablesDateTimeEnd);
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorVariablesDateTimeStart);
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorVariablesSeparator);
            ProjectCreatorVariablesInfo.Controls.Add(ProjectCreatorVariablesDatePointer);
            ProjectCreatorVariablesInfo.Name = "ProjectCreatorVariablesInfo";
            ProjectCreatorVariablesInfo.TabStop = false;
            // 
            // ProjectCreatorVariablesSubtasksLimitInput
            // 
            resources.ApplyResources(ProjectCreatorVariablesSubtasksLimitInput, "ProjectCreatorVariablesSubtasksLimitInput");
            ProjectCreatorVariablesSubtasksLimitInput.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            ProjectCreatorVariablesSubtasksLimitInput.Name = "ProjectCreatorVariablesSubtasksLimitInput";
            ProjectCreatorVariablesSubtasksLimitInput.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // ProjectCreatorVariablesTasksLimitInput
            // 
            resources.ApplyResources(ProjectCreatorVariablesTasksLimitInput, "ProjectCreatorVariablesTasksLimitInput");
            ProjectCreatorVariablesTasksLimitInput.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            ProjectCreatorVariablesTasksLimitInput.Name = "ProjectCreatorVariablesTasksLimitInput";
            ProjectCreatorVariablesTasksLimitInput.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // ProjectCreatorVariablesLimitTasksCheck
            // 
            resources.ApplyResources(ProjectCreatorVariablesLimitTasksCheck, "ProjectCreatorVariablesLimitTasksCheck");
            ProjectCreatorVariablesLimitTasksCheck.Name = "ProjectCreatorVariablesLimitTasksCheck";
            ProjectCreatorVariablesLimitTasksCheck.UseVisualStyleBackColor = true;
            // 
            // ProjectCreatorVariablesDynamicDatesCheck
            // 
            resources.ApplyResources(ProjectCreatorVariablesDynamicDatesCheck, "ProjectCreatorVariablesDynamicDatesCheck");
            ProjectCreatorVariablesDynamicDatesCheck.Name = "ProjectCreatorVariablesDynamicDatesCheck";
            ProjectCreatorVariablesDynamicDatesCheck.UseVisualStyleBackColor = true;
            // 
            // ProjectCreatorCreateButton
            // 
            resources.ApplyResources(ProjectCreatorCreateButton, "ProjectCreatorCreateButton");
            ProjectCreatorCreateButton.Name = "ProjectCreatorCreateButton";
            ProjectCreatorCreateButton.UseVisualStyleBackColor = true;
            ProjectCreatorCreateButton.Click += ProjectCreatorCreateButton_Click;
            // 
            // ProjectCreatorVariablesLimitSubtasksPointer
            // 
            resources.ApplyResources(ProjectCreatorVariablesLimitSubtasksPointer, "ProjectCreatorVariablesLimitSubtasksPointer");
            ProjectCreatorVariablesLimitSubtasksPointer.Name = "ProjectCreatorVariablesLimitSubtasksPointer";
            // 
            // ProjectCreatorVariablesLimitTasksPointer
            // 
            resources.ApplyResources(ProjectCreatorVariablesLimitTasksPointer, "ProjectCreatorVariablesLimitTasksPointer");
            ProjectCreatorVariablesLimitTasksPointer.Name = "ProjectCreatorVariablesLimitTasksPointer";
            // 
            // ProjectCreatorVariablesDateTimeEnd
            // 
            resources.ApplyResources(ProjectCreatorVariablesDateTimeEnd, "ProjectCreatorVariablesDateTimeEnd");
            ProjectCreatorVariablesDateTimeEnd.Format = DateTimePickerFormat.Short;
            ProjectCreatorVariablesDateTimeEnd.Name = "ProjectCreatorVariablesDateTimeEnd";
            // 
            // ProjectCreatorVariablesDateTimeStart
            // 
            resources.ApplyResources(ProjectCreatorVariablesDateTimeStart, "ProjectCreatorVariablesDateTimeStart");
            ProjectCreatorVariablesDateTimeStart.Format = DateTimePickerFormat.Short;
            ProjectCreatorVariablesDateTimeStart.Name = "ProjectCreatorVariablesDateTimeStart";
            // 
            // ProjectCreatorVariablesSeparator
            // 
            resources.ApplyResources(ProjectCreatorVariablesSeparator, "ProjectCreatorVariablesSeparator");
            ProjectCreatorVariablesSeparator.Name = "ProjectCreatorVariablesSeparator";
            // 
            // ProjectCreatorVariablesDatePointer
            // 
            resources.ApplyResources(ProjectCreatorVariablesDatePointer, "ProjectCreatorVariablesDatePointer");
            ProjectCreatorVariablesDatePointer.Name = "ProjectCreatorVariablesDatePointer";
            // 
            // ProjectCreator
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ProjectCreatorVariablesInfo);
            Controls.Add(ProjectCreatorEmployeeInfo);
            Controls.Add(ProjectCreatorStructureInfo);
            Controls.Add(ProjectCreatorBaseInfo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProjectCreator";
            ProjectCreatorBaseInfo.ResumeLayout(false);
            ProjectCreatorBaseInfo.PerformLayout();
            ProjectCreatorStructureInfo.ResumeLayout(false);
            ProjectCreatorStructureInfo.PerformLayout();
            ProjectCreatorEmployeeInfo.ResumeLayout(false);
            ProjectCreatorEmployeeInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ProjectCreatorEmployeesChosenList).EndInit();
            ((System.ComponentModel.ISupportInitialize)ProjectCreatorEmployeesList).EndInit();
            ProjectCreatorVariablesInfo.ResumeLayout(false);
            ProjectCreatorVariablesInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ProjectCreatorVariablesSubtasksLimitInput).EndInit();
            ((System.ComponentModel.ISupportInitialize)ProjectCreatorVariablesTasksLimitInput).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox ProjectCreatorBaseInfo;
        private GroupBox ProjectCreatorStructureInfo;
        private GroupBox ProjectCreatorEmployeeInfo;
        private GroupBox ProjectCreatorVariablesInfo;
        private Label ProjectCreatorProjectEmployeeInput;
        private TextBox ProjectCreatorProjectNameInput;
        private Label ProjectCreatorProjectEmployeePointer;
        private Label ProjectCreatorProjectNamePointer;
        private Label ProjectCreatorEmployeesSearchPointer;
        private Label ProjectCreatorVariablesDatePointer;
        private DateTimePicker ProjectCreatorVariablesDateTimeStart;
        private Label ProjectCreatorVariablesSeparator;
        private Button ProjectCreatorEmployeesAddButton;
        private Button ProjectCreatorCreateButton;
        private Label ProjectCreatorVariablesLimitSubtasksPointer;
        private Label ProjectCreatorVariablesLimitTasksPointer;
        private DateTimePicker ProjectCreatorVariablesDateTimeEnd;
        private CheckBox ProjectCreatorStructureLinearCheck;
        private CheckBox ProjectCreatorStructureSecureCheck;
        private CheckBox ProjectCreatorVariablesLimitTasksCheck;
        private CheckBox ProjectCreatorVariablesDynamicDatesCheck;
        private Button ProjectCreatorEmployeesRemoveButton;
        private NumericUpDown ProjectCreatorVariablesSubtasksLimitInput;
        private NumericUpDown ProjectCreatorVariablesTasksLimitInput;
        private DataGridView ProjectCreatorEmployeesChosenList;
        private DataGridView ProjectCreatorEmployeesList;
        private ComboBox ProjectCreatorProjectResponsibleInput;
        private ComboBox ProjectCreatorEmployeeInput;
    }
}