namespace Forms
{
    partial class FormPrintSettings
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
            label1 = new Label();
            comboBoxFontStyle = new ComboBox();
            buttonSave = new Button();
            label2 = new Label();
            comboBoxFontSize = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(110, 20);
            label1.TabIndex = 0;
            label1.Text = "Стиль шрифта:";
            // 
            // comboBoxFontStyle
            // 
            comboBoxFontStyle.FormattingEnabled = true;
            comboBoxFontStyle.Location = new Point(139, 6);
            comboBoxFontStyle.Name = "comboBoxFontStyle";
            comboBoxFontStyle.Size = new Size(206, 28);
            comboBoxFontStyle.TabIndex = 1;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(239, 101);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(106, 29);
            buttonSave.TabIndex = 2;
            buttonSave.Text = "Применить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 54);
            label2.Name = "label2";
            label2.Size = new Size(121, 20);
            label2.TabIndex = 3;
            label2.Text = "Размер шрифта:";
            // 
            // comboBoxFontSize
            // 
            comboBoxFontSize.FormattingEnabled = true;
            comboBoxFontSize.Location = new Point(139, 54);
            comboBoxFontSize.Name = "comboBoxFontSize";
            comboBoxFontSize.Size = new Size(206, 28);
            comboBoxFontSize.TabIndex = 4;
            // 
            // FormPrintSettings
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(362, 145);
            Controls.Add(comboBoxFontSize);
            Controls.Add(label2);
            Controls.Add(buttonSave);
            Controls.Add(comboBoxFontStyle);
            Controls.Add(label1);
            MaximumSize = new Size(380, 192);
            MinimumSize = new Size(380, 192);
            Name = "FormPrintSettings";
            Text = "Задание параметров отчетов";
            Load += FormPrintSettings_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBoxFontStyle;
        private Button buttonSave;
        private Label label2;
        private ComboBox comboBoxFontSize;
    }
}