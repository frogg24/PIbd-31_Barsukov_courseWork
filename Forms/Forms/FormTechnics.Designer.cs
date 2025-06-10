namespace Forms
{
    partial class FormTechnics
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
            dataGridViewTechnics = new DataGridView();
            buttonReset = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTechnics).BeginInit();
            SuspendLayout();
            // 
            // labelSortType
            // 
            labelSortType.AutoSize = true;
            labelSortType.Location = new Point(12, 42);
            labelSortType.Name = "labelSortType";
            labelSortType.Size = new Size(120, 20);
            labelSortType.TabIndex = 15;
            labelSortType.Text = "Нет сортировки";
            // 
            // buttonSort
            // 
            buttonSort.Location = new Point(368, 12);
            buttonSort.Name = "buttonSort";
            buttonSort.Size = new Size(120, 27);
            buttonSort.TabIndex = 14;
            buttonSort.Text = "Сортировать";
            buttonSort.UseVisualStyleBackColor = true;
            buttonSort.Click += buttonSort_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(694, 12);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 27);
            buttonDelete.TabIndex = 13;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(594, 12);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 27);
            buttonUpdate.TabIndex = 12;
            buttonUpdate.Text = "Изменить";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(494, 12);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 27);
            buttonAdd.TabIndex = 11;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(268, 12);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(94, 27);
            buttonSearch.TabIndex = 10;
            buttonSearch.Text = "Поиск";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(12, 12);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(250, 27);
            textBoxSearch.TabIndex = 9;
            // 
            // dataGridViewTechnics
            // 
            dataGridViewTechnics.AllowUserToAddRows = false;
            dataGridViewTechnics.AllowUserToDeleteRows = false;
            dataGridViewTechnics.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTechnics.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTechnics.Location = new Point(12, 65);
            dataGridViewTechnics.MultiSelect = false;
            dataGridViewTechnics.Name = "dataGridViewTechnics";
            dataGridViewTechnics.RowHeadersVisible = false;
            dataGridViewTechnics.RowHeadersWidth = 51;
            dataGridViewTechnics.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTechnics.Size = new Size(776, 450);
            dataGridViewTechnics.TabIndex = 8;
            // 
            // buttonReset
            // 
            buttonReset.Location = new Point(240, 13);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(22, 26);
            buttonReset.TabIndex = 39;
            buttonReset.Text = "X";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            // 
            // FormTechnics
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
            Controls.Add(dataGridViewTechnics);
            MinimumSize = new Size(818, 574);
            Name = "FormTechnics";
            Text = "Список техники";
            Load += FormTechnics_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewTechnics).EndInit();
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
        private DataGridView dataGridViewTechnics;
        private Button buttonReset;
    }
}