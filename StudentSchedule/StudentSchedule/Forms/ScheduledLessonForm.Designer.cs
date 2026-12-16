namespace StudentSchedule.Forms
{
    partial class ScheduledLessonForm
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
            labelStudentGroup = new Label();
            labelClassroom = new Label();
            labelTeacher = new Label();
            labelCurriculumEntry = new Label();
            labelLessonType = new Label();
            labelLessonDate = new Label();
            labelPairNumber = new Label();
            comboBoxStudentGroup = new ComboBox();
            comboBoxClassroom = new ComboBox();
            comboBoxTeacher = new ComboBox();
            comboBoxCurriculumEntry = new ComboBox();
            comboBoxLessonType = new ComboBox();
            dateTimePickerLessonDate = new DateTimePicker();
            numericUpDownPairNumber = new NumericUpDown();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPairNumber).BeginInit();
            SuspendLayout(); 
            labelStudentGroup.AutoSize = true;
            labelStudentGroup.Location = new Point(20, 23);
            labelStudentGroup.Name = "labelStudentGroup";
            labelStudentGroup.Size = new Size(45, 15);
            labelStudentGroup.TabIndex = 0;
            labelStudentGroup.Text = "Группа"; 
            labelClassroom.AutoSize = true;
            labelClassroom.Location = new Point(20, 63);
            labelClassroom.Name = "labelClassroom";
            labelClassroom.Size = new Size(65, 15);
            labelClassroom.TabIndex = 1;
            labelClassroom.Text = "Аудитория"; 
            labelTeacher.AutoSize = true;
            labelTeacher.Location = new Point(20, 103);
            labelTeacher.Name = "labelTeacher";
            labelTeacher.Size = new Size(88, 15);
            labelTeacher.TabIndex = 2;
            labelTeacher.Text = "Преподаватель"; 
            labelCurriculumEntry.AutoSize = true;
            labelCurriculumEntry.Location = new Point(20, 143);
            labelCurriculumEntry.Name = "labelCurriculumEntry";
            labelCurriculumEntry.Size = new Size(104, 15);
            labelCurriculumEntry.TabIndex = 3;
            labelCurriculumEntry.Text = "Дисциплина плана"; 
            labelLessonType.AutoSize = true;
            labelLessonType.Location = new Point(20, 183);
            labelLessonType.Name = "labelLessonType";
            labelLessonType.Size = new Size(77, 15);
            labelLessonType.TabIndex = 4;
            labelLessonType.Text = "Вид занятия"; 
            labelLessonDate.AutoSize = true;
            labelLessonDate.Location = new Point(20, 223);
            labelLessonDate.Name = "labelLessonDate";
            labelLessonDate.Size = new Size(34, 15);
            labelLessonDate.TabIndex = 5;
            labelLessonDate.Text = "Дата"; 
            labelPairNumber.AutoSize = true;
            labelPairNumber.Location = new Point(20, 263);
            labelPairNumber.Name = "labelPairNumber";
            labelPairNumber.Size = new Size(75, 15);
            labelPairNumber.TabIndex = 6;
            labelPairNumber.Text = "Номер пары"; 
            comboBoxStudentGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStudentGroup.FormattingEnabled = true;
            comboBoxStudentGroup.Location = new Point(190, 20);
            comboBoxStudentGroup.Name = "comboBoxStudentGroup";
            comboBoxStudentGroup.Size = new Size(260, 23);
            comboBoxStudentGroup.TabIndex = 7;
            // 
            // comboBoxClassroom
            // 
            comboBoxClassroom.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxClassroom.FormattingEnabled = true;
            comboBoxClassroom.Location = new Point(190, 60);
            comboBoxClassroom.Name = "comboBoxClassroom";
            comboBoxClassroom.Size = new Size(260, 23);
            comboBoxClassroom.TabIndex = 8; 
            comboBoxTeacher.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTeacher.FormattingEnabled = true;
            comboBoxTeacher.Location = new Point(190, 100);
            comboBoxTeacher.Name = "comboBoxTeacher";
            comboBoxTeacher.Size = new Size(260, 23);
            comboBoxTeacher.TabIndex = 9; 
            comboBoxCurriculumEntry.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCurriculumEntry.FormattingEnabled = true;
            comboBoxCurriculumEntry.Location = new Point(190, 140);
            comboBoxCurriculumEntry.Name = "comboBoxCurriculumEntry";
            comboBoxCurriculumEntry.Size = new Size(260, 23);
            comboBoxCurriculumEntry.TabIndex = 10; 
            comboBoxLessonType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxLessonType.FormattingEnabled = true;
            comboBoxLessonType.Location = new Point(190, 180);
            comboBoxLessonType.Name = "comboBoxLessonType";
            comboBoxLessonType.Size = new Size(260, 23);
            comboBoxLessonType.TabIndex = 11; 
            dateTimePickerLessonDate.Format = DateTimePickerFormat.Short;
            dateTimePickerLessonDate.Location = new Point(190, 220);
            dateTimePickerLessonDate.Name = "dateTimePickerLessonDate";
            dateTimePickerLessonDate.Size = new Size(260, 23);
            dateTimePickerLessonDate.TabIndex = 12; 
            numericUpDownPairNumber.Location = new Point(190, 260);
            numericUpDownPairNumber.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            numericUpDownPairNumber.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownPairNumber.Name = "numericUpDownPairNumber";
            numericUpDownPairNumber.Size = new Size(260, 23);
            numericUpDownPairNumber.TabIndex = 13;
            numericUpDownPairNumber.Value = new decimal(new int[] { 1, 0, 0, 0 }); 
            buttonSave.Location = new Point(240, 310);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 30);
            buttonSave.TabIndex = 14;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click; 
            buttonCancel.Location = new Point(350, 310);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 30);
            buttonCancel.TabIndex = 15;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click; 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 360);
            Controls.Add(labelStudentGroup);
            Controls.Add(labelClassroom);
            Controls.Add(labelTeacher);
            Controls.Add(labelCurriculumEntry);
            Controls.Add(labelLessonType);
            Controls.Add(labelLessonDate);
            Controls.Add(labelPairNumber);
            Controls.Add(comboBoxStudentGroup);
            Controls.Add(comboBoxClassroom);
            Controls.Add(comboBoxTeacher);
            Controls.Add(comboBoxCurriculumEntry);
            Controls.Add(comboBoxLessonType);
            Controls.Add(dateTimePickerLessonDate);
            Controls.Add(numericUpDownPairNumber);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ScheduledLessonForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Занятие расписания";
            ((System.ComponentModel.ISupportInitialize)numericUpDownPairNumber).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelStudentGroup;
        private Label labelClassroom;
        private Label labelTeacher;
        private Label labelCurriculumEntry;
        private Label labelLessonType;
        private Label labelLessonDate;
        private Label labelPairNumber;
        private ComboBox comboBoxStudentGroup;
        private ComboBox comboBoxClassroom;
        private ComboBox comboBoxTeacher;
        private ComboBox comboBoxCurriculumEntry;
        private ComboBox comboBoxLessonType;
        private DateTimePicker dateTimePickerLessonDate;
        private NumericUpDown numericUpDownPairNumber;
        private Button buttonSave;
        private Button buttonCancel;
    }
}