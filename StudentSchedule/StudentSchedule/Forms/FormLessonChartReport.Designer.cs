namespace StudentSchedule.Forms;

partial class FormLessonChartReport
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
        labelDate = new Label();
        dateTimePickerDate = new DateTimePicker();
        buttonBuild = new Button();
        buttonCancel = new Button();
        SuspendLayout();
        //
        // labelDate
        //
        labelDate.AutoSize = true;
        labelDate.Location = new Point(25, 28);
        labelDate.Name = "labelDate";
        labelDate.Size = new Size(77, 15);
        labelDate.TabIndex = 0;
        labelDate.Text = "Дата занятий";
        //
        // dateTimePickerDate
        //
        dateTimePickerDate.Format = DateTimePickerFormat.Short;
        dateTimePickerDate.Location = new Point(150, 25);
        dateTimePickerDate.Name = "dateTimePickerDate";
        dateTimePickerDate.Size = new Size(165, 23);
        dateTimePickerDate.TabIndex = 1;
        //
        // buttonBuild
        //
        buttonBuild.Location = new Point(25, 80);
        buttonBuild.Name = "buttonBuild";
        buttonBuild.Size = new Size(140, 34);
        buttonBuild.TabIndex = 2;
        buttonBuild.Text = "Сформировать";
        buttonBuild.UseVisualStyleBackColor = true;
        buttonBuild.Click += ButtonBuildClick;
        //
        // buttonCancel
        //
        buttonCancel.Location = new Point(175, 80);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(140, 34);
        buttonCancel.TabIndex = 3;
        buttonCancel.Text = "Закрыть";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.Click += ButtonCancelClick;
        //
        // FormLessonChartReport
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(340, 140);
        Controls.Add(labelDate);
        Controls.Add(dateTimePickerDate);
        Controls.Add(buttonBuild);
        Controls.Add(buttonCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormLessonChartReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Диаграмма занятий в PDF";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label labelDate;
    private DateTimePicker dateTimePickerDate;
    private Button buttonBuild;
    private Button buttonCancel;
}