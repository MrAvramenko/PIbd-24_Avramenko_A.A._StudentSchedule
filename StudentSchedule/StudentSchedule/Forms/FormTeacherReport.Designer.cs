namespace StudentSchedule.Forms;

partial class FormTeacherReport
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
        labelTeacher = new Label();
        comboBoxTeacher = new ComboBox();
        labelDateFrom = new Label();
        dateTimePickerFrom = new DateTimePicker();
        labelDateTo = new Label();
        dateTimePickerTo = new DateTimePicker();
        buttonBuild = new Button();
        buttonCancel = new Button();
        SuspendLayout();
        //
        // labelTeacher
        //
        labelTeacher.AutoSize = true;
        labelTeacher.Location = new Point(25, 28);
        labelTeacher.Name = "labelTeacher";
        labelTeacher.Size = new Size(85, 15);
        labelTeacher.TabIndex = 0;
        labelTeacher.Text = "Преподаватель";
        //
        // comboBoxTeacher
        //
        comboBoxTeacher.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxTeacher.FormattingEnabled = true;
        comboBoxTeacher.Location = new Point(150, 25);
        comboBoxTeacher.Name = "comboBoxTeacher";
        comboBoxTeacher.Size = new Size(215, 23);
        comboBoxTeacher.TabIndex = 1;
        //
        // labelDateFrom
        //
        labelDateFrom.AutoSize = true;
        labelDateFrom.Location = new Point(25, 73);
        labelDateFrom.Name = "labelDateFrom";
        labelDateFrom.Size = new Size(58, 15);
        labelDateFrom.TabIndex = 2;
        labelDateFrom.Text = "Период с";
        //
        // dateTimePickerFrom
        //
        dateTimePickerFrom.Format = DateTimePickerFormat.Short;
        dateTimePickerFrom.Location = new Point(150, 70);
        dateTimePickerFrom.Name = "dateTimePickerFrom";
        dateTimePickerFrom.Size = new Size(215, 23);
        dateTimePickerFrom.TabIndex = 3;
        //
        // labelDateTo
        //
        labelDateTo.AutoSize = true;
        labelDateTo.Location = new Point(25, 118);
        labelDateTo.Name = "labelDateTo";
        labelDateTo.Size = new Size(64, 15);
        labelDateTo.TabIndex = 4;
        labelDateTo.Text = "Период по";
        //
        // dateTimePickerTo
        //
        dateTimePickerTo.Format = DateTimePickerFormat.Short;
        dateTimePickerTo.Location = new Point(150, 115);
        dateTimePickerTo.Name = "dateTimePickerTo";
        dateTimePickerTo.Size = new Size(215, 23);
        dateTimePickerTo.TabIndex = 5;
        //
        // buttonBuild
        //
        buttonBuild.Location = new Point(25, 170);
        buttonBuild.Name = "buttonBuild";
        buttonBuild.Size = new Size(160, 34);
        buttonBuild.TabIndex = 6;
        buttonBuild.Text = "Сформировать";
        buttonBuild.UseVisualStyleBackColor = true;
        buttonBuild.Click += ButtonBuildClick;
        //
        // buttonCancel
        //
        buttonCancel.Location = new Point(205, 170);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(160, 34);
        buttonCancel.TabIndex = 7;
        buttonCancel.Text = "Закрыть";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.Click += ButtonCancelClick;
        //
        // FormTeacherReport
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(390, 230);
        Controls.Add(labelTeacher);
        Controls.Add(comboBoxTeacher);
        Controls.Add(labelDateFrom);
        Controls.Add(dateTimePickerFrom);
        Controls.Add(labelDateTo);
        Controls.Add(dateTimePickerTo);
        Controls.Add(buttonBuild);
        Controls.Add(buttonCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormTeacherReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Операции преподавателя в Excel";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label labelTeacher;
    private ComboBox comboBoxTeacher;
    private Label labelDateFrom;
    private DateTimePicker dateTimePickerFrom;
    private Label labelDateTo;
    private DateTimePicker dateTimePickerTo;
    private Button buttonBuild;
    private Button buttonCancel;
}