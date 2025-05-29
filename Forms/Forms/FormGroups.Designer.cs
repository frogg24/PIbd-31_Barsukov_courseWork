namespace Forms
{
    partial class FormGroups
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonDelete = new Button();
            buttonUpdate = new Button();
            buttonAdd = new Button();
            buttonSearch = new Button();
            textBoxSearch = new TextBox();
            dataGridViewGroups = new DataGridView();
            buttonNoSort = new Button();
            buttonGroupSort = new Button();
            buttonDepSort = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGroups).BeginInit();
            SuspendLayout();
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(694, 12);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 27);
            buttonDelete.TabIndex = 21;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(594, 12);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 27);
            buttonUpdate.TabIndex = 20;
            buttonUpdate.Text = "Изменить";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(494, 12);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 27);
            buttonAdd.TabIndex = 19;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(268, 12);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(94, 27);
            buttonSearch.TabIndex = 18;
            buttonSearch.Text = "Поиск";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(12, 12);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(250, 27);
            textBoxSearch.TabIndex = 17;
            // 
            // dataGridViewGroups
            // 
            dataGridViewGroups.AllowUserToAddRows = false;
            dataGridViewGroups.AllowUserToDeleteRows = false;
            dataGridViewGroups.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewGroups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGroups.Location = new Point(12, 80);
            dataGridViewGroups.MultiSelect = false;
            dataGridViewGroups.Name = "dataGridViewGroups";
            dataGridViewGroups.RowHeadersVisible = false;
            dataGridViewGroups.RowHeadersWidth = 51;
            dataGridViewGroups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewGroups.Size = new Size(776, 435);
            dataGridViewGroups.TabIndex = 16;
            // 
            // buttonNoSort
            // 
            buttonNoSort.Location = new Point(12, 45);
            buttonNoSort.Name = "buttonNoSort";
            buttonNoSort.Size = new Size(137, 29);
            buttonNoSort.TabIndex = 22;
            buttonNoSort.Text = "Без сортировки";
            buttonNoSort.UseVisualStyleBackColor = true;
            buttonNoSort.Click += buttonNoSort_Click;
            // 
            // buttonGroupSort
            // 
            buttonGroupSort.Location = new Point(155, 45);
            buttonGroupSort.Name = "buttonGroupSort";
            buttonGroupSort.Size = new Size(207, 29);
            buttonGroupSort.TabIndex = 23;
            buttonGroupSort.Text = "Сортировка по названию";
            buttonGroupSort.UseVisualStyleBackColor = true;
            buttonGroupSort.Click += buttonGroupSort_Click;
            // 
            // buttonDepSort
            // 
            buttonDepSort.Location = new Point(368, 45);
            buttonDepSort.Name = "buttonDepSort";
            buttonDepSort.Size = new Size(187, 29);
            buttonDepSort.TabIndex = 24;
            buttonDepSort.Text = "Сортировка по кафедре";
            buttonDepSort.UseVisualStyleBackColor = true;
            buttonDepSort.Click += buttonDepSort_Click;
            // 
            // FormGroups
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 527);
            Controls.Add(buttonDepSort);
            Controls.Add(buttonGroupSort);
            Controls.Add(buttonNoSort);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonAdd);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(dataGridViewGroups);
            Name = "FormGroups";
            Text = "FormGroups";
            Load += FormGroups_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewGroups).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonDelete;
        private Button buttonUpdate;
        private Button buttonAdd;
        private Button buttonSearch;
        private TextBox textBoxSearch;
        private DataGridView dataGridViewGroups;
        private Button buttonNoSort;
        private Button buttonGroupSort;
        private Button buttonDepSort;
    }
}