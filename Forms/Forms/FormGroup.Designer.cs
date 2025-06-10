namespace Forms
{
    partial class FormGroup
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
            textName = new TextBox();
            labelName = new Label();
            labelDep = new Label();
            comboBoxDep = new ComboBox();
            buttonSave = new Button();
            SuspendLayout();
            // 
            // textName
            // 
            textName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textName.Location = new Point(133, 9);
            textName.MaxLength = 100;
            textName.Name = "textName";
            textName.Size = new Size(195, 27);
            textName.TabIndex = 0;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 12);
            labelName.Name = "labelName";
            labelName.Size = new Size(115, 20);
            labelName.TabIndex = 1;
            labelName.Text = "Номер группы:";
            // 
            // labelDep
            // 
            labelDep.AutoSize = true;
            labelDep.Location = new Point(12, 53);
            labelDep.Name = "labelDep";
            labelDep.Size = new Size(72, 20);
            labelDep.TabIndex = 2;
            labelDep.Text = "Кафедра:";
            // 
            // comboBoxDep
            // 
            comboBoxDep.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBoxDep.FormattingEnabled = true;
            comboBoxDep.Location = new Point(90, 50);
            comboBoxDep.Name = "comboBoxDep";
            comboBoxDep.Size = new Size(238, 28);
            comboBoxDep.TabIndex = 3;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonSave.Location = new Point(12, 95);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(316, 29);
            buttonSave.TabIndex = 4;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // FormGroup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(342, 136);
            Controls.Add(buttonSave);
            Controls.Add(comboBoxDep);
            Controls.Add(labelDep);
            Controls.Add(labelName);
            Controls.Add(textName);
            MaximumSize = new Size(800, 183);
            MinimumSize = new Size(360, 183);
            Name = "FormGroup";
            Text = "Создание группы";
            Load += FormGroup_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textName;
        private Label labelName;
        private Label labelDep;
        private ComboBox comboBoxDep;
        private Button buttonSave;
    }
}