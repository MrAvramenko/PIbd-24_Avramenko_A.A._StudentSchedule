namespace StudentSchedule.Forms
{
    partial class CurriculumEntryForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelDisciplineName = new Label();
            labelCourse = new Label();
            labelLectureCount = new Label();
            labelLaboratoryCount = new Label();
            textBoxDisciplineName = new TextBox();
            numericUpDownCourse = new NumericUpDown();
            numericUpDownLectureCount = new NumericUpDown();
            numericUpDownLaboratoryCount = new NumericUpDown();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCourse).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLectureCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLaboratoryCount).BeginInit();
            SuspendLayout(); 
            labelDisciplineName.AutoSize = true;
            labelDisciplineName.Location = new Point(20, 23);
            labelDisciplineName.Name = "labelDisciplineName";
            labelDisciplineName.Size = new Size(70, 15);
            labelDisciplineName.TabIndex = 0;
            labelDisciplineName.Text = "Дисциплина"; 
            labelCourse.AutoSize = true;
            labelCourse.Location = new Point(20, 63);
            labelCourse.Name = "labelCourse";
            labelCourse.Size = new Size(35, 15);
            labelCourse.TabIndex = 1;
            labelCourse.Text = "Курс"; 
            labelLectureCount.AutoSize = true;
            labelLectureCount.Location = new Point(20, 103);
            labelLectureCount.Name = "labelLectureCount";
            labelLectureCount.Size = new Size(110, 15);
            labelLectureCount.TabIndex = 2;
            labelLectureCount.Text = "Количество лекций"; 
            labelLaboratoryCount.AutoSize = true;
            labelLaboratoryCount.Location = new Point(20, 143);
            labelLaboratoryCount.Name = "labelLaboratoryCount";
            labelLaboratoryCount.Size = new Size(150, 15);
            labelLaboratoryCount.TabIndex = 3;
            labelLaboratoryCount.Text = "Количество лабораторных"; 
            textBoxDisciplineName.Location = new Point(200, 20);
            textBoxDisciplineName.Name = "textBoxDisciplineName";
            textBoxDisciplineName.Size = new Size(230, 23);
            textBoxDisciplineName.TabIndex = 4; 
            numericUpDownCourse.Location = new Point(200, 60);
            numericUpDownCourse.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            numericUpDownCourse.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownCourse.Name = "numericUpDownCourse";
            numericUpDownCourse.Size = new Size(230, 23);
            numericUpDownCourse.TabIndex = 5;
            numericUpDownCourse.Value = new decimal(new int[] { 1, 0, 0, 0 }); 
            numericUpDownLectureCount.Location = new Point(200, 100);
            numericUpDownLectureCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownLectureCount.Name = "numericUpDownLectureCount";
            numericUpDownLectureCount.Size = new Size(230, 23);
            numericUpDownLectureCount.TabIndex = 6; 
            numericUpDownLaboratoryCount.Location = new Point(200, 140);
            numericUpDownLaboratoryCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownLaboratoryCount.Name = "numericUpDownLaboratoryCount";
            numericUpDownLaboratoryCount.Size = new Size(230, 23);
            numericUpDownLaboratoryCount.TabIndex = 7; 
            buttonSave.Location = new Point(220, 190);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 30);
            buttonSave.TabIndex = 8;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click; 
            buttonCancel.Location = new Point(330, 190);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 30);
            buttonCancel.TabIndex = 9;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click; 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 240);
            Controls.Add(labelDisciplineName);
            Controls.Add(labelCourse);
            Controls.Add(labelLectureCount);
            Controls.Add(labelLaboratoryCount);
            Controls.Add(textBoxDisciplineName);
            Controls.Add(numericUpDownCourse);
            Controls.Add(numericUpDownLectureCount);
            Controls.Add(numericUpDownLaboratoryCount);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "CurriculumEntryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Дисциплина учебного плана";
            ((System.ComponentModel.ISupportInitialize)numericUpDownCourse).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLectureCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownLaboratoryCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDisciplineName;
        private Label labelCourse;
        private Label labelLectureCount;
        private Label labelLaboratoryCount;
        private TextBox textBoxDisciplineName;
        private NumericUpDown numericUpDownCourse;
        private NumericUpDown numericUpDownLectureCount;
        private NumericUpDown numericUpDownLaboratoryCount;
        private Button buttonSave;
        private Button buttonCancel;
    }
}