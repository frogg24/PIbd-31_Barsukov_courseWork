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
            checkedListBoxDeps = new CheckedListBox();
            buttonFilter = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            buttonResetFilter = new Button();
            buttonReset = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGroups).BeginInit();
            groupBox1.SuspendLayout();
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
            dataGridViewGroups.Location = new Point(12, 48);
            dataGridViewGroups.MultiSelect = false;
            dataGridViewGroups.Name = "dataGridViewGroups";
            dataGridViewGroups.RowHeadersVisible = false;
            dataGridViewGroups.RowHeadersWidth = 51;
            dataGridViewGroups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewGroups.Size = new Size(776, 467);
            dataGridViewGroups.TabIndex = 16;
            // 
            // checkedListBoxDeps
            // 
            checkedListBoxDeps.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            checkedListBoxDeps.FormattingEnabled = true;
            checkedListBoxDeps.HorizontalScrollbar = true;
            checkedListBoxDeps.Location = new Point(11, 48);
            checkedListBoxDeps.Name = "checkedListBoxDeps";
            checkedListBoxDeps.Size = new Size(279, 422);
            checkedListBoxDeps.TabIndex = 22;
            // 
            // buttonFilter
            // 
            buttonFilter.Anchor = AnchorStyles.Bottom;
            buttonFilter.Location = new Point(11, 486);
            buttonFilter.Name = "buttonFilter";
            buttonFilter.Size = new Size(251, 29);
            buttonFilter.TabIndex = 23;
            buttonFilter.Text = "Применить";
            buttonFilter.UseVisualStyleBackColor = true;
            buttonFilter.Click += buttonFilter_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 19);
            label1.Name = "label1";
            label1.Size = new Size(155, 20);
            label1.TabIndex = 24;
            label1.Text = "Фильтр по кафедрам";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonResetFilter);
            groupBox1.Controls.Add(buttonFilter);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(checkedListBoxDeps);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Location = new Point(794, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(306, 527);
            groupBox1.TabIndex = 25;
            groupBox1.TabStop = false;
            // 
            // buttonResetFilter
            // 
            buttonResetFilter.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            buttonResetFilter.Location = new Point(268, 487);
            buttonResetFilter.Name = "buttonResetFilter";
            buttonResetFilter.Size = new Size(22, 28);
            buttonResetFilter.TabIndex = 27;
            buttonResetFilter.Text = "X";
            buttonResetFilter.UseVisualStyleBackColor = true;
            buttonResetFilter.Click += buttonResetFilter_Click;
            // 
            // buttonReset
            // 
            buttonReset.Location = new Point(240, 13);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(22, 26);
            buttonReset.TabIndex = 26;
            buttonReset.Text = "X";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            // 
            // FormGroups
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 527);
            Controls.Add(buttonReset);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonAdd);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(dataGridViewGroups);
            Controls.Add(groupBox1);
            MinimumSize = new Size(1118, 574);
            Name = "FormGroups";
            Text = "Список групп";
            Load += FormGroups_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewGroups).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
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
        private CheckedListBox checkedListBoxDeps;
        private Button buttonFilter;
        private Label label1;
        private GroupBox groupBox1;
        private Button buttonReset;
        private Button buttonResetFilter;
    }
}