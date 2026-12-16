namespace StudentSchedule.Forms
{
    partial class StudentGroupForm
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
            labelName = new Label();
            labelSize = new Label();
            labelCourse = new Label();
            textBoxName = new TextBox();
            numericUpDownSize = new NumericUpDown();
            numericUpDownCourse = new NumericUpDown();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCourse).BeginInit();
            SuspendLayout(); 
            labelName.AutoSize = true;
            labelName.Location = new Point(20, 23);
            labelName.Name = "labelName";
            labelName.Size = new Size(104, 15);
            labelName.TabIndex = 0;
            labelName.Text = "Название группы"; 
            labelSize.AutoSize = true;
            labelSize.Location = new Point(20, 63);
            labelSize.Name = "labelSize";
            labelSize.Size = new Size(120, 15);
            labelSize.TabIndex = 1;
            labelSize.Text = "Количество студентов"; 
            labelCourse.AutoSize = true;
            labelCourse.Location = new Point(20, 103);
            labelCourse.Name = "labelCourse";
            labelCourse.Size = new Size(35, 15);
            labelCourse.TabIndex = 2;
            labelCourse.Text = "Курс"; 
            textBoxName.Location = new Point(170, 20);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(200, 23);
            textBoxName.TabIndex = 3; 
            numericUpDownSize.Location = new Point(170, 60);
            numericUpDownSize.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDownSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownSize.Name = "numericUpDownSize";
            numericUpDownSize.Size = new Size(200, 23);
            numericUpDownSize.TabIndex = 4;
            numericUpDownSize.Value = new decimal(new int[] { 1, 0, 0, 0 }); 
            numericUpDownCourse.Location = new Point(170, 100);
            numericUpDownCourse.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            numericUpDownCourse.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownCourse.Name = "numericUpDownCourse";
            numericUpDownCourse.Size = new Size(200, 23);
            numericUpDownCourse.TabIndex = 5;
            numericUpDownCourse.Value = new decimal(new int[] { 1, 0, 0, 0 }); 
            buttonSave.Location = new Point(170, 150);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 30);
            buttonSave.TabIndex = 6;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click; 
            buttonCancel.Location = new Point(280, 150);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 30);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click; 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 200);
            Controls.Add(labelName);
            Controls.Add(labelSize);
            Controls.Add(labelCourse);
            Controls.Add(textBoxName);
            Controls.Add(numericUpDownSize);
            Controls.Add(numericUpDownCourse);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "StudentGroupForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Группа студентов";
            ((System.ComponentModel.ISupportInitialize)numericUpDownSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCourse).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName;
        private Label labelSize;
        private Label labelCourse;
        private TextBox textBoxName;
        private NumericUpDown numericUpDownSize;
        private NumericUpDown numericUpDownCourse;
        private Button buttonSave;
        private Button buttonCancel;
    }
}