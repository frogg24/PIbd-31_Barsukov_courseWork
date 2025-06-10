namespace Forms
{
    partial class FormRooms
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
            dataGridViewRooms = new DataGridView();
            groupBox1 = new GroupBox();
            buttonResetFilter = new Button();
            buttonFilter = new Button();
            checkedListBoxBuilds = new CheckedListBox();
            label2 = new Label();
            checkedListBoxAva = new CheckedListBox();
            label1 = new Label();
            buttonNotAv = new Button();
            buttonAv = new Button();
            buttonAddTec = new Button();
            buttonHistory = new Button();
            buttonRepair = new Button();
            buttonCard = new Button();
            buttonReset = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRooms).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(694, 12);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 27);
            buttonDelete.TabIndex = 30;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(594, 12);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 27);
            buttonUpdate.TabIndex = 29;
            buttonUpdate.Text = "Изменить";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(494, 12);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 27);
            buttonAdd.TabIndex = 28;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(268, 12);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(94, 27);
            buttonSearch.TabIndex = 27;
            buttonSearch.Text = "Поиск";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(12, 12);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(250, 27);
            textBoxSearch.TabIndex = 26;
            // 
            // dataGridViewRooms
            // 
            dataGridViewRooms.AllowUserToAddRows = false;
            dataGridViewRooms.AllowUserToDeleteRows = false;
            dataGridViewRooms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRooms.Location = new Point(12, 116);
            dataGridViewRooms.MultiSelect = false;
            dataGridViewRooms.Name = "dataGridViewRooms";
            dataGridViewRooms.ReadOnly = true;
            dataGridViewRooms.RowHeadersVisible = false;
            dataGridViewRooms.RowHeadersWidth = 51;
            dataGridViewRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRooms.Size = new Size(776, 399);
            dataGridViewRooms.TabIndex = 25;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonResetFilter);
            groupBox1.Controls.Add(buttonFilter);
            groupBox1.Controls.Add(checkedListBoxBuilds);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(checkedListBoxAva);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Location = new Point(794, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(306, 527);
            groupBox1.TabIndex = 31;
            groupBox1.TabStop = false;
            // 
            // buttonResetFilter
            // 
            buttonResetFilter.Location = new Point(272, 487);
            buttonResetFilter.Name = "buttonResetFilter";
            buttonResetFilter.Size = new Size(22, 28);
            buttonResetFilter.TabIndex = 39;
            buttonResetFilter.Text = "X";
            buttonResetFilter.UseVisualStyleBackColor = true;
            buttonResetFilter.Click += buttonResetFilter_Click;
            // 
            // buttonFilter
            // 
            buttonFilter.Location = new Point(6, 486);
            buttonFilter.Name = "buttonFilter";
            buttonFilter.Size = new Size(266, 29);
            buttonFilter.TabIndex = 4;
            buttonFilter.Text = "Применить";
            buttonFilter.UseVisualStyleBackColor = true;
            buttonFilter.Click += buttonFilter_Click;
            // 
            // checkedListBoxBuilds
            // 
            checkedListBoxBuilds.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkedListBoxBuilds.FormattingEnabled = true;
            checkedListBoxBuilds.Location = new Point(6, 185);
            checkedListBoxBuilds.Name = "checkedListBoxBuilds";
            checkedListBoxBuilds.Size = new Size(288, 290);
            checkedListBoxBuilds.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 162);
            label2.Name = "label2";
            label2.Size = new Size(156, 20);
            label2.TabIndex = 2;
            label2.Text = "Фильтр по корпусам:";
            // 
            // checkedListBoxAva
            // 
            checkedListBoxAva.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkedListBoxAva.FormattingEnabled = true;
            checkedListBoxAva.Location = new Point(6, 45);
            checkedListBoxAva.Name = "checkedListBoxAva";
            checkedListBoxAva.Size = new Size(288, 114);
            checkedListBoxAva.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(175, 20);
            label1.TabIndex = 0;
            label1.Text = "Фильтр по доступности:";
            // 
            // buttonNotAv
            // 
            buttonNotAv.Location = new Point(137, 46);
            buttonNotAv.Name = "buttonNotAv";
            buttonNotAv.Size = new Size(125, 64);
            buttonNotAv.TabIndex = 33;
            buttonNotAv.Text = "Вывести из эксплуатации";
            buttonNotAv.UseVisualStyleBackColor = true;
            buttonNotAv.Click += buttonNotAv_Click;
            // 
            // buttonAv
            // 
            buttonAv.Location = new Point(12, 46);
            buttonAv.Name = "buttonAv";
            buttonAv.Size = new Size(119, 64);
            buttonAv.TabIndex = 32;
            buttonAv.Text = "Ввести в эксплуатацию";
            buttonAv.UseVisualStyleBackColor = true;
            buttonAv.Click += buttonAv_Click;
            // 
            // buttonAddTec
            // 
            buttonAddTec.Location = new Point(638, 81);
            buttonAddTec.Name = "buttonAddTec";
            buttonAddTec.Size = new Size(150, 29);
            buttonAddTec.TabIndex = 34;
            buttonAddTec.Text = "Работа с техникой";
            buttonAddTec.UseVisualStyleBackColor = true;
            buttonAddTec.Click += buttonAddTec_Click;
            // 
            // buttonHistory
            // 
            buttonHistory.Location = new Point(638, 46);
            buttonHistory.Name = "buttonHistory";
            buttonHistory.Size = new Size(150, 29);
            buttonHistory.TabIndex = 35;
            buttonHistory.Text = "Просмотр истории";
            buttonHistory.UseVisualStyleBackColor = true;
            buttonHistory.Click += buttonHistory_Click;
            // 
            // buttonRepair
            // 
            buttonRepair.Location = new Point(268, 46);
            buttonRepair.Name = "buttonRepair";
            buttonRepair.Size = new Size(125, 64);
            buttonRepair.TabIndex = 36;
            buttonRepair.Text = "Ремонт";
            buttonRepair.UseVisualStyleBackColor = true;
            buttonRepair.Click += buttonRepair_Click;
            // 
            // buttonCard
            // 
            buttonCard.Location = new Point(399, 46);
            buttonCard.Name = "buttonCard";
            buttonCard.Size = new Size(125, 64);
            buttonCard.TabIndex = 37;
            buttonCard.Text = "Просмотр карточки";
            buttonCard.UseVisualStyleBackColor = true;
            buttonCard.Click += buttonCard_Click;
            // 
            // buttonReset
            // 
            buttonReset.Location = new Point(240, 13);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(22, 26);
            buttonReset.TabIndex = 38;
            buttonReset.Text = "X";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            // 
            // FormRooms
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 527);
            Controls.Add(buttonReset);
            Controls.Add(buttonCard);
            Controls.Add(buttonRepair);
            Controls.Add(buttonHistory);
            Controls.Add(buttonAddTec);
            Controls.Add(buttonNotAv);
            Controls.Add(buttonAv);
            Controls.Add(groupBox1);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonAdd);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(dataGridViewRooms);
            MinimumSize = new Size(1118, 574);
            Name = "FormRooms";
            Text = "Список аудиторий";
            Load += FormRooms_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewRooms).EndInit();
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
        private DataGridView dataGridViewRooms;
        private GroupBox groupBox1;
        private Label label1;
        private CheckedListBox checkedListBoxAva;
        private Label label2;
        private CheckedListBox checkedListBoxBuilds;
        private Button buttonFilter;
        private Button buttonNotAv;
        private Button buttonAv;
        private Button buttonAddTec;
        private Button buttonHistory;
        private Button buttonRepair;
        private Button buttonCard;
        private Button buttonResetFilter;
        private Button buttonReset;
    }
}