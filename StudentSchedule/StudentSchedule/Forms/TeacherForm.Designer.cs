namespace StudentSchedule.Forms
{
    partial class TeacherForm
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
            labelFullName = new Label();
            textBoxFullName = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout(); 
            labelFullName.AutoSize = true;
            labelFullName.Location = new Point(20, 23);
            labelFullName.Name = "labelFullName";
            labelFullName.Size = new Size(120, 15);
            labelFullName.TabIndex = 0;
            labelFullName.Text = "ФИО преподавателя"; 
            textBoxFullName.Location = new Point(170, 20);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(300, 23);
            textBoxFullName.TabIndex = 1; 
            buttonSave.Location = new Point(260, 70);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(100, 30);
            buttonSave.TabIndex = 2;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click; 
            buttonCancel.Location = new Point(370, 70);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(100, 30);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += ButtonCancel_Click; 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 120);
            Controls.Add(labelFullName);
            Controls.Add(textBoxFullName);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "TeacherForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Преподаватель";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFullName;
        private TextBox textBoxFullName;
        private Button buttonSave;
        private Button buttonCancel;
    }
}