namespace Forms
{
    partial class FormRoom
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
            comboBoxBuildings = new ComboBox();
            textName = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)textName).BeginInit();
            SuspendLayout();
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(12, 92);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(316, 29);
            buttonSave.TabIndex = 9;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // labelBuilding
            // 
            labelBuilding.AutoSize = true;
            labelBuilding.Location = new Point(12, 50);
            labelBuilding.Name = "labelBuilding";
            labelBuilding.Size = new Size(62, 20);
            labelBuilding.TabIndex = 7;
            labelBuilding.Text = "Корпус:";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 9);
            labelName.Name = "labelName";
            labelName.Size = new Size(138, 20);
            labelName.TabIndex = 6;
            labelName.Text = "Номер аудитории:";
            // 
            // comboBoxBuildings
            // 
            comboBoxBuildings.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBoxBuildings.FormattingEnabled = true;
            comboBoxBuildings.Location = new Point(80, 47);
            comboBoxBuildings.Name = "comboBoxBuildings";
            comboBoxBuildings.Size = new Size(248, 28);
            comboBoxBuildings.TabIndex = 11;
            // 
            // textName
            // 
            textName.Location = new Point(156, 7);
            textName.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            textName.Name = "textName";
            textName.Size = new Size(172, 27);
            textName.TabIndex = 12;
            // 
            // FormRoom
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(342, 138);
            Controls.Add(textName);
            Controls.Add(comboBoxBuildings);
            Controls.Add(buttonSave);
            Controls.Add(labelBuilding);
            Controls.Add(labelName);
            Name = "FormRoom";
            Text = "Создание аудитории";
            Load += FormRoom_Load;
            ((System.ComponentModel.ISupportInitialize)textName).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSave;
        private Label labelBuilding;
        private Label labelName;
        private ComboBox comboBoxBuildings;
        private NumericUpDown textName;
    }
}