namespace StudentSchedule.Forms;

partial class FormDirectoryReport
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        checkBoxClassrooms = new CheckBox();
        checkBoxStudentGroups = new CheckBox();
        checkBoxTeachers = new CheckBox();
        checkBoxCurriculumEntries = new CheckBox();
        buttonBuild = new Button();
        buttonCancel = new Button();
        SuspendLayout();
        checkBoxClassrooms.AutoSize = true;
        checkBoxClassrooms.Checked = true;
        checkBoxClassrooms.CheckState = CheckState.Checked;
        checkBoxClassrooms.Location = new Point(30, 25);
        checkBoxClassrooms.Name = "checkBoxClassrooms";
        checkBoxClassrooms.Size = new Size(94, 19);
        checkBoxClassrooms.TabIndex = 0;
        checkBoxClassrooms.Text = "Аудитории";
        checkBoxClassrooms.UseVisualStyleBackColor = true;
        checkBoxStudentGroups.AutoSize = true;
        checkBoxStudentGroups.Checked = true;
        checkBoxStudentGroups.CheckState = CheckState.Checked;
        checkBoxStudentGroups.Location = new Point(30, 60);
        checkBoxStudentGroups.Name = "checkBoxStudentGroups";
        checkBoxStudentGroups.Size = new Size(125, 19);
        checkBoxStudentGroups.TabIndex = 1;
        checkBoxStudentGroups.Text = "Группы студентов";
        checkBoxStudentGroups.UseVisualStyleBackColor = true;
        checkBoxTeachers.AutoSize = true;
        checkBoxTeachers.Checked = true;
        checkBoxTeachers.CheckState = CheckState.Checked;
        checkBoxTeachers.Location = new Point(30, 95);
        checkBoxTeachers.Name = "checkBoxTeachers";
        checkBoxTeachers.Size = new Size(107, 19);
        checkBoxTeachers.TabIndex = 2;
        checkBoxTeachers.Text = "Преподаватели";
        checkBoxTeachers.UseVisualStyleBackColor = true;
        checkBoxCurriculumEntries.AutoSize = true;
        checkBoxCurriculumEntries.Checked = true;
        checkBoxCurriculumEntries.CheckState = CheckState.Checked;
        checkBoxCurriculumEntries.Location = new Point(30, 130);
        checkBoxCurriculumEntries.Name = "checkBoxCurriculumEntries";
        checkBoxCurriculumEntries.Size = new Size(98, 19);
        checkBoxCurriculumEntries.TabIndex = 3;
        checkBoxCurriculumEntries.Text = "Учебный план";
        checkBoxCurriculumEntries.UseVisualStyleBackColor = true;
        buttonBuild.Location = new Point(30, 175);
        buttonBuild.Name = "buttonBuild";
        buttonBuild.Size = new Size(140, 34);
        buttonBuild.TabIndex = 4;
        buttonBuild.Text = "Сформировать";
        buttonBuild.UseVisualStyleBackColor = true;
        buttonBuild.Click += ButtonBuildClick;
        buttonCancel.Location = new Point(190, 175);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(120, 34);
        buttonCancel.TabIndex = 5;
        buttonCancel.Text = "Закрыть";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.Click += ButtonCancelClick;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(340, 230);
        Controls.Add(checkBoxClassrooms);
        Controls.Add(checkBoxStudentGroups);
        Controls.Add(checkBoxTeachers);
        Controls.Add(checkBoxCurriculumEntries);
        Controls.Add(buttonBuild);
        Controls.Add(buttonCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormDirectoryReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Выгрузка справочников в Word";
        ResumeLayout(false);
        PerformLayout();
    }

    private CheckBox checkBoxClassrooms;
    private CheckBox checkBoxStudentGroups;
    private CheckBox checkBoxTeachers;
    private CheckBox checkBoxCurriculumEntries;
    private Button buttonBuild;
    private Button buttonCancel;
}