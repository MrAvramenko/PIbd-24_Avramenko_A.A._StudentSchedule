namespace StudentSchedule.Forms
{
    partial class StudentGroupsForm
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
            dataGridViewData = new DataGridView();
            panelButtons = new Panel();
            buttonAdd = new Button();
            buttonUpdate = new Button();
            buttonDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData).BeginInit();
            panelButtons.SuspendLayout();
            SuspendLayout(); 
            dataGridViewData.AllowUserToAddRows = false;
            dataGridViewData.AllowUserToDeleteRows = false;
            dataGridViewData.AllowUserToResizeRows = false;
            dataGridViewData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewData.Dock = DockStyle.Fill;
            dataGridViewData.Location = new Point(0, 0);
            dataGridViewData.MultiSelect = false;
            dataGridViewData.Name = "dataGridViewData";
            dataGridViewData.ReadOnly = true;
            dataGridViewData.RowHeadersVisible = false;
            dataGridViewData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewData.Size = new Size(544, 411);
            dataGridViewData.TabIndex = 0; 
            panelButtons.Controls.Add(buttonAdd);
            panelButtons.Controls.Add(buttonUpdate);
            panelButtons.Controls.Add(buttonDelete);
            panelButtons.Dock = DockStyle.Right;
            panelButtons.Location = new Point(544, 0);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(140, 411);
            panelButtons.TabIndex = 1; 
            buttonAdd.Location = new Point(10, 10);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(120, 30);
            buttonAdd.TabIndex = 0;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += ButtonAdd_Click; 
            buttonUpdate.Location = new Point(10, 50);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(120, 30);
            buttonUpdate.TabIndex = 1;
            buttonUpdate.Text = "Изменить";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += ButtonUpdate_Click; 
            buttonDelete.Location = new Point(10, 90);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(120, 30);
            buttonDelete.TabIndex = 2;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += ButtonDelete_Click; 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 411);
            Controls.Add(dataGridViewData);
            Controls.Add(panelButtons);
            Name = "StudentGroupsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Группы студентов";
            Load += StudentGroupsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewData).EndInit();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewData;
        private Panel panelButtons;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonDelete;
    }
}