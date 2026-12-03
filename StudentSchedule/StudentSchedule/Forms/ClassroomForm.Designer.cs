namespace StudentSchedule.Forms
{
    partial class ClassroomForm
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
            labelNumber = new Label();
            labelCapacity = new Label();
            labelRoomType = new Label();
            textBoxNumber = new TextBox();
            numericUpDownCapacity = new NumericUpDown();
            comboBoxRoomType = new ComboBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCapacity).BeginInit();
            SuspendLayout(); 
            labelNumber.AutoSize = true;
            labelNumber.Location = new Point(20, 23);
            labelNumber.Name = "labelNumber";
            labelNumber.Size = new Size(104, 15);
            labelNumber.TabIndex = 0;
            labelNumber.Text = "Номер аудитории"; 
            labelCapacity.AutoSize = true;
            labelCapacity.Location = new Point(20, 63);
            labelCapacity.Name = "labelCapacity";
            labelCapacity.Size = new Size(99, 15);
            labelCapacity.TabIndex = 1;
            labelCapacity.Text = "Количество мест"; 
            labelRoomType.AutoSize = true;
            labelRoomType.Location = new Point(20, 103);
            labelRoomType.Name = "labelRoomType";
            labelRoomType.Size = new Size(94, 15);
            labelRoomType.TabIndex = 2;
            labelRoomType.Text = "Тип аудитории"; 
            textBoxNumber.Location = new Point(170, 20);
            textBoxNumber.Name = "textBoxNumber";
            textBoxNumber.Size = new Size(200, 23);
            textBoxNumber.TabIndex = 3; 
            numericUpDownCapacity.Location = new Point(170, 60);
            numericUpDownCapacity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownCapacity.Name = "numericUpDownCapacity";
            numericUpDownCapacity.Size = new Size(200, 23);
            numericUpDownCapacity.TabIndex = 4;
            numericUpDownCapacity.Value = new decimal(new int[] { 1, 0, 0, 0 }); 
            comboBoxRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRoomType.FormattingEnabled = true;
            comboBoxRoomType.Location = new Point(170, 100);
            comboBoxRoomType.Name = "comboBoxRoomType";
            comboBoxRoomType.Size = new Size(200, 23);
            comboBoxRoomType.TabIndex = 5; 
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
            Controls.Add(labelNumber);
            Controls.Add(labelCapacity);
            Controls.Add(labelRoomType);
            Controls.Add(textBoxNumber);
            Controls.Add(numericUpDownCapacity);
            Controls.Add(comboBoxRoomType);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ClassroomForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Аудитория";
            ((System.ComponentModel.ISupportInitialize)numericUpDownCapacity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelNumber;
        private Label labelCapacity;
        private Label labelRoomType;
        private TextBox textBoxNumber;
        private NumericUpDown numericUpDownCapacity;
        private ComboBox comboBoxRoomType;
        private Button buttonSave;
        private Button buttonCancel;
    }
}