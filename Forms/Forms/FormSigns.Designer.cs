namespace Forms
{
    partial class FormSigns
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
            dataGridViewSigns = new DataGridView();
            position = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            buttonOK = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSigns).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewSigns
            // 
            dataGridViewSigns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewSigns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSigns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSigns.Columns.AddRange(new DataGridViewColumn[] { position, name });
            dataGridViewSigns.Location = new Point(12, 47);
            dataGridViewSigns.Name = "dataGridViewSigns";
            dataGridViewSigns.RowHeadersWidth = 51;
            dataGridViewSigns.Size = new Size(776, 391);
            dataGridViewSigns.TabIndex = 0;
            // 
            // position
            // 
            position.HeaderText = "Должность";
            position.MinimumWidth = 6;
            position.Name = "position";
            // 
            // name
            // 
            name.HeaderText = "ФИО";
            name.MinimumWidth = 6;
            name.Name = "name";
            // 
            // buttonOK
            // 
            buttonOK.Location = new Point(12, 12);
            buttonOK.Name = "buttonOK";
            buttonOK.Size = new Size(94, 29);
            buttonOK.TabIndex = 1;
            buttonOK.Text = "Сохранить";
            buttonOK.UseVisualStyleBackColor = true;
            buttonOK.Click += buttonOK_Click;
            // 
            // FormSigns
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonOK);
            Controls.Add(dataGridViewSigns);
            MinimumSize = new Size(818, 497);
            Name = "FormSigns";
            Text = "Задание подписей";
            ((System.ComponentModel.ISupportInitialize)dataGridViewSigns).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewSigns;
        private DataGridViewTextBoxColumn position;
        private DataGridViewTextBoxColumn name;
        private Button buttonOK;
    }
}