namespace Forms
{
    partial class FormDepartments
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
            labelSortType = new Label();
            buttonSort = new Button();
            buttonDelete = new Button();
            buttonUpdate = new Button();
            buttonAdd = new Button();
            buttonSearch = new Button();
            textBoxSearch = new TextBox();
            dataGridViewDepartments = new DataGridView();
            buttonReset = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDepartments).BeginInit();
            SuspendLayout();
            // 
            // labelSortType
            // 
            labelSortType.AutoSize = true;
            labelSortType.Location = new Point(12, 42);
            labelSortType.Name = "labelSortType";
            labelSortType.Size = new Size(120, 20);
            labelSortType.TabIndex = 23;
            labelSortType.Text = "Нет сортировки";
            // 
            // buttonSort
            // 
            buttonSort.Location = new Point(368, 12);
            buttonSort.Name = "buttonSort";
            buttonSort.Size = new Size(120, 27);
            buttonSort.TabIndex = 22;
            buttonSort.Text = "Сортировать";
            buttonSort.UseVisualStyleBackColor = true;
            buttonSort.Click += buttonSort_Click;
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
            // dataGridViewDepartments
            // 
            dataGridViewDepartments.AllowUserToAddRows = false;
            dataGridViewDepartments.AllowUserToDeleteRows = false;
            dataGridViewDepartments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewDepartments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDepartments.Location = new Point(12, 65);
            dataGridViewDepartments.MultiSelect = false;
            dataGridViewDepartments.Name = "dataGridViewDepartments";
            dataGridViewDepartments.RowHeadersVisible = false;
            dataGridViewDepartments.RowHeadersWidth = 51;
            dataGridViewDepartments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDepartments.Size = new Size(776, 450);
            dataGridViewDepartments.TabIndex = 16;
            // 
            // buttonReset
            // 
            buttonReset.Location = new Point(240, 12);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(22, 29);
            buttonReset.TabIndex = 24;
            buttonReset.Text = "X";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            // 
            // FormDepartments
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 527);
            Controls.Add(buttonReset);
            Controls.Add(labelSortType);
            Controls.Add(buttonSort);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonAdd);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(dataGridViewDepartments);
            MinimumSize = new Size(818, 574);
            Name = "FormDepartments";
            Text = "Список кафедр";
            Load += FormDepartments_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewDepartments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSortType;
        private Button buttonSort;
        private Button buttonDelete;
        private Button buttonUpdate;
        private Button buttonAdd;
        private Button buttonSearch;
        private TextBox textBoxSearch;
        private DataGridView dataGridViewDepartments;
        private Button buttonReset;
    }
}