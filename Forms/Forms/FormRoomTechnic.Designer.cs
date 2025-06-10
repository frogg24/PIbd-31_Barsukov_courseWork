namespace Forms
{
    partial class FormRoomTechnic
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
            buttonSave = new Button();
            labelBuilding = new Label();
            labelName = new Label();
            comboBoxTecs = new ComboBox();
            numericUpDownQ = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQ).BeginInit();
            SuspendLayout();
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(12, 92);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(316, 29);
            buttonSave.TabIndex = 15;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // labelBuilding
            // 
            labelBuilding.AutoSize = true;
            labelBuilding.Location = new Point(12, 50);
            labelBuilding.Name = "labelBuilding";
            labelBuilding.Size = new Size(93, 20);
            labelBuilding.TabIndex = 14;
            labelBuilding.Text = "Количество:";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 9);
            labelName.Name = "labelName";
            labelName.Size = new Size(68, 20);
            labelName.TabIndex = 13;
            labelName.Text = "Техника:";
            // 
            // comboBoxTecs
            // 
            comboBoxTecs.FormattingEnabled = true;
            comboBoxTecs.Location = new Point(86, 6);
            comboBoxTecs.Name = "comboBoxTecs";
            comboBoxTecs.Size = new Size(242, 28);
            comboBoxTecs.TabIndex = 16;
            // 
            // numericUpDownQ
            // 
            numericUpDownQ.Location = new Point(111, 48);
            numericUpDownQ.Name = "numericUpDownQ";
            numericUpDownQ.Size = new Size(217, 27);
            numericUpDownQ.TabIndex = 17;
            // 
            // FormRoomTechnic
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(342, 129);
            Controls.Add(numericUpDownQ);
            Controls.Add(comboBoxTecs);
            Controls.Add(buttonSave);
            Controls.Add(labelBuilding);
            Controls.Add(labelName);
            MaximumSize = new Size(360, 176);
            MinimumSize = new Size(360, 176);
            Name = "FormRoomTechnic";
            Text = "Привязка техники";
            Load += FormRoomTechnic_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownQ).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSave;
        private Label labelBuilding;
        private Label labelName;
        private ComboBox comboBoxTecs;
        private NumericUpDown numericUpDownQ;
    }
}