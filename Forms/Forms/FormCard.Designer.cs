namespace Forms
{
    partial class FormCard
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
            labelName = new Label();
            dataGridViewTec = new DataGridView();
            dataGridViewHistory = new DataGridView();
            buttonPrint = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTec).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewHistory).BeginInit();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 14F);
            labelName.Location = new Point(12, 9);
            labelName.Name = "labelName";
            labelName.Size = new Size(152, 32);
            labelName.TabIndex = 0;
            labelName.Text = "Аудитория 0";
            // 
            // dataGridViewTec
            // 
            dataGridViewTec.AllowUserToAddRows = false;
            dataGridViewTec.AllowUserToDeleteRows = false;
            dataGridViewTec.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTec.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTec.Location = new Point(0, 44);
            dataGridViewTec.MultiSelect = false;
            dataGridViewTec.Name = "dataGridViewTec";
            dataGridViewTec.ReadOnly = true;
            dataGridViewTec.RowHeadersVisible = false;
            dataGridViewTec.RowHeadersWidth = 51;
            dataGridViewTec.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTec.Size = new Size(800, 285);
            dataGridViewTec.TabIndex = 32;
            // 
            // dataGridViewHistory
            // 
            dataGridViewHistory.AllowUserToAddRows = false;
            dataGridViewHistory.AllowUserToDeleteRows = false;
            dataGridViewHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewHistory.Location = new Point(0, 347);
            dataGridViewHistory.MultiSelect = false;
            dataGridViewHistory.Name = "dataGridViewHistory";
            dataGridViewHistory.ReadOnly = true;
            dataGridViewHistory.RowHeadersVisible = false;
            dataGridViewHistory.RowHeadersWidth = 51;
            dataGridViewHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewHistory.Size = new Size(800, 263);
            dataGridViewHistory.TabIndex = 33;
            // 
            // buttonPrint
            // 
            buttonPrint.Location = new Point(694, 12);
            buttonPrint.Name = "buttonPrint";
            buttonPrint.Size = new Size(94, 29);
            buttonPrint.TabIndex = 34;
            buttonPrint.Text = "Печать";
            buttonPrint.UseVisualStyleBackColor = true;
            buttonPrint.Click += buttonPrint_Click;
            // 
            // FormCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 610);
            Controls.Add(buttonPrint);
            Controls.Add(dataGridViewHistory);
            Controls.Add(dataGridViewTec);
            Controls.Add(labelName);
            MinimumSize = new Size(818, 657);
            Name = "FormCard";
            Text = "Карточка аудитории";
            Load += FormCard_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewTec).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName;
        private DataGridView dataGridViewTec;
        private DataGridView dataGridViewHistory;
        private Button buttonPrint;
    }
}