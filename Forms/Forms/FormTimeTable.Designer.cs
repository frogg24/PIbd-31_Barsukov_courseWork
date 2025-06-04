namespace Forms
{
    partial class FormTimeTable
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
            comboBoxGroup = new ComboBox();
            label1 = new Label();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            monday = new DataGridViewTextBoxColumn();
            Tuesday = new DataGridViewTextBoxColumn();
            Wednesday = new DataGridViewTextBoxColumn();
            Thursday = new DataGridViewTextBoxColumn();
            Friday = new DataGridViewTextBoxColumn();
            Saturday = new DataGridViewTextBoxColumn();
            buttonANAL = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // comboBoxGroup
            // 
            comboBoxGroup.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBoxGroup.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBoxGroup.FormattingEnabled = true;
            comboBoxGroup.Location = new Point(79, 12);
            comboBoxGroup.Name = "comboBoxGroup";
            comboBoxGroup.Size = new Size(186, 28);
            comboBoxGroup.TabIndex = 1;
            comboBoxGroup.SelectedIndexChanged += comboBoxGroup_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 2;
            label1.Text = "Группа:";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(dataGridView1);
            panel1.Location = new Point(12, 46);
            panel1.Name = "panel1";
            panel1.Size = new Size(1267, 579);
            panel1.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { monday, Tuesday, Wednesday, Thursday, Friday, Saturday });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 75;
            dataGridView1.ScrollBars = ScrollBars.None;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridView1.Size = new Size(1267, 579);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            dataGridView1.CellMouseDown += dataGridView1_CellMouseDown;
            // 
            // monday
            // 
            monday.HeaderText = "Понедельник";
            monday.MinimumWidth = 6;
            monday.Name = "monday";
            monday.ReadOnly = true;
            // 
            // Tuesday
            // 
            Tuesday.HeaderText = "Вторник";
            Tuesday.MinimumWidth = 6;
            Tuesday.Name = "Tuesday";
            Tuesday.ReadOnly = true;
            // 
            // Wednesday
            // 
            Wednesday.HeaderText = "Среда";
            Wednesday.MinimumWidth = 6;
            Wednesday.Name = "Wednesday";
            Wednesday.ReadOnly = true;
            // 
            // Thursday
            // 
            Thursday.HeaderText = "Четверг";
            Thursday.MinimumWidth = 6;
            Thursday.Name = "Thursday";
            Thursday.ReadOnly = true;
            // 
            // Friday
            // 
            Friday.HeaderText = "Пятница";
            Friday.MinimumWidth = 6;
            Friday.Name = "Friday";
            Friday.ReadOnly = true;
            // 
            // Saturday
            // 
            Saturday.HeaderText = "Суббота";
            Saturday.MinimumWidth = 6;
            Saturday.Name = "Saturday";
            Saturday.ReadOnly = true;
            // 
            // buttonANAL
            // 
            buttonANAL.Location = new Point(271, 12);
            buttonANAL.Name = "buttonANAL";
            buttonANAL.Size = new Size(329, 29);
            buttonANAL.TabIndex = 4;
            buttonANAL.Text = "Анализ загруженности аудиторного фонда";
            buttonANAL.UseVisualStyleBackColor = true;
            buttonANAL.Click += buttonANAL_Click;
            // 
            // FormTimeTable
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1291, 637);
            Controls.Add(buttonANAL);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(comboBoxGroup);
            Name = "FormTimeTable";
            Text = "FormTimeTable";
            WindowState = FormWindowState.Maximized;
            Load += FormTimeTable_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox comboBoxGroup;
        private Label label1;
        private Panel panel1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn monday;
        private DataGridViewTextBoxColumn Tuesday;
        private DataGridViewTextBoxColumn Wednesday;
        private DataGridViewTextBoxColumn Thursday;
        private DataGridViewTextBoxColumn Friday;
        private DataGridViewTextBoxColumn Saturday;
        private Button buttonANAL;
    }
}