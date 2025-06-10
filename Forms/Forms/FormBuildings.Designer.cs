namespace Forms
{
    partial class FormBuildings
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
            dataGridViewBuildings = new DataGridView();
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            buttonAdd = new Button();
            buttonUpdate = new Button();
            buttonDelete = new Button();
            buttonSort = new Button();
            labelSortType = new Label();
            buttonReset = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBuildings).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewBuildings
            // 
            dataGridViewBuildings.AllowUserToAddRows = false;
            dataGridViewBuildings.AllowUserToDeleteRows = false;
            dataGridViewBuildings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewBuildings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBuildings.Location = new Point(12, 69);
            dataGridViewBuildings.MultiSelect = false;
            dataGridViewBuildings.Name = "dataGridViewBuildings";
            dataGridViewBuildings.RowHeadersVisible = false;
            dataGridViewBuildings.RowHeadersWidth = 51;
            dataGridViewBuildings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewBuildings.Size = new Size(776, 446);
            dataGridViewBuildings.TabIndex = 0;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(12, 12);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(250, 27);
            textBoxSearch.TabIndex = 1;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(268, 12);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(94, 27);
            buttonSearch.TabIndex = 2;
            buttonSearch.Text = "Поиск";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(494, 12);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 27);
            buttonAdd.TabIndex = 3;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(594, 12);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 27);
            buttonUpdate.TabIndex = 4;
            buttonUpdate.Text = "Изменить";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(694, 12);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 27);
            buttonDelete.TabIndex = 5;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonSort
            // 
            buttonSort.Location = new Point(368, 12);
            buttonSort.Name = "buttonSort";
            buttonSort.Size = new Size(120, 27);
            buttonSort.TabIndex = 6;
            buttonSort.Text = "Сортировать";
            buttonSort.UseVisualStyleBackColor = true;
            buttonSort.Click += buttonSort_Click;
            // 
            // labelSortType
            // 
            labelSortType.AutoSize = true;
            labelSortType.Location = new Point(12, 46);
            labelSortType.Name = "labelSortType";
            labelSortType.Size = new Size(120, 20);
            labelSortType.TabIndex = 7;
            labelSortType.Text = "Нет сортировки";
            // 
            // buttonReset
            // 
            buttonReset.Location = new Point(240, 12);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(22, 29);
            buttonReset.TabIndex = 8;
            buttonReset.Text = "X";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            // 
            // FormBuildings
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
            Controls.Add(dataGridViewBuildings);
            MinimumSize = new Size(818, 574);
            Name = "FormBuildings";
            Text = "Список корпусов";
            Load += FormBuildings_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewBuildings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewBuildings;
        private TextBox textBoxSearch;
        private Button buttonSearch;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonDelete;
        private Button buttonSort;
        private Label labelSortType;
        private Button buttonReset;
    }
}