namespace StudentSchedule.Forms
{
    partial class TeachingAssignmentForm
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
            labelTeacher = new Label();
            comboBoxTeacher = new ComboBox();
            labelItems = new Label();
            labelHint = new Label();
            dataGridViewItems = new DataGridView();
            columnCurriculumEntry = new DataGridViewComboBoxColumn();
            columnLecture = new DataGridViewCheckBoxColumn();
            columnLaboratory = new DataGridViewCheckBoxColumn();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems).BeginInit();
            SuspendLayout(); 
            labelTeacher.AutoSize = true;
            labelTeacher.Location = new Point(20, 23);
            labelTeacher.Name = "labelTeacher";
            labelTeacher.Size = new Size(88, 15);
            labelTeacher.TabIndex = 0;
            labelTeacher.Text = "Преподаватель"; 
            comboBoxTeacher.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTeacher.FormattingEnabled = true;
            comboBoxTeacher.Location = new Point(140, 20);
            comboBoxTeacher.Name = "comboBoxTeacher";
            comboBoxTeacher.Size = new Size(300, 23);
            comboBoxTeacher.TabIndex = 1; 
            labelItems.AutoSize = true;
            labelItems.Location = new Point(20, 63);
            labelItems.Name = "labelItems";
            labelItems.Size = new Size(70, 15);
            labelItems.TabIndex = 2;
            labelItems.Text = "Дисциплины"; 
            labelHint.AutoSize = true;
            labelHint.Location = new Point(140, 63);
            labelHint.Name = "labelHint";
            labelHint.Size = new Size(380, 15);
            labelHint.TabIndex = 3;
            labelHint.Text = "Для удаления строки выделите ее слева и нажмите Delete"; 
            dataGridViewItems.AllowUserToResizeRows = false;
            dataGridViewItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewItems.Columns.AddRange(new DataGridViewColumn[] { columnCurriculumEntry, columnLecture, columnLaboratory });
            dataGridViewItems.Location = new Point(20, 90);
            dataGridViewItems.Name = "dataGridViewItems";
            dataGridViewItems.Size = new Size(560, 220);
            dataGridViewItems.TabIndex = 4;
            dataGridViewItems.DataError += DataGridViewItems_DataError; 
            columnCurriculumEntry.FillWeight = 200F;
            columnCurriculumEntry.HeaderText = "Дисциплина плана";
            columnCurriculumEntry.Name = "ColumnCurriculumEntry"; 
            columnLecture.HeaderText = "Лекции";
            columnLecture.Name = "ColumnLecture"; 
            columnLaboratory.HeaderText = "Лабораторные";
            columnLaboratory.Name = "ColumnLaboratory"; 
            buttonSave.Location = new Point(370, 325);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 30);
            buttonSave.TabIndex = 5;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click; 
            buttonCancel.Location = new Point(480, 325);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 30);
            buttonCancel.TabIndex = 6;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click; 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 375);
            Controls.Add(labelTeacher);
            Controls.Add(comboBoxTeacher);
            Controls.Add(labelItems);
            Controls.Add(labelHint);
            Controls.Add(dataGridViewItems);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "TeachingAssignmentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Назначение дисциплин преподавателю";
            ((System.ComponentModel.ISupportInitialize)dataGridViewItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTeacher;
        private ComboBox comboBoxTeacher;
        private Label labelItems;
        private Label labelHint;
        private DataGridView dataGridViewItems;
        private DataGridViewComboBoxColumn columnCurriculumEntry;
        private DataGridViewCheckBoxColumn columnLecture;
        private DataGridViewCheckBoxColumn columnLaboratory;
        private Button buttonSave;
        private Button buttonCancel;
    }
}