namespace Forms
{
    partial class FormBuilding
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonSave = new Button();
            labelNumber = new Label();
            numberText = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numberText).BeginInit();
            SuspendLayout();
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(12, 59);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(276, 29);
            buttonSave.TabIndex = 1;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // labelNumber
            // 
            labelNumber.AutoSize = true;
            labelNumber.Location = new Point(12, 18);
            labelNumber.Name = "labelNumber";
            labelNumber.Size = new Size(120, 20);
            labelNumber.TabIndex = 2;
            labelNumber.Text = "Номер корпуса:";
            // 
            // numberText
            // 
            numberText.Location = new Point(138, 16);
            numberText.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numberText.Name = "numberText";
            numberText.Size = new Size(150, 27);
            numberText.TabIndex = 3;
            // 
            // FormBuilding
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(306, 113);
            Controls.Add(numberText);
            Controls.Add(labelNumber);
            Controls.Add(buttonSave);
            MaximumSize = new Size(324, 160);
            MinimumSize = new Size(324, 160);
            Name = "FormBuilding";
            Text = "Создание корпуса";
            Load += FormBuilding_Load;
            ((System.ComponentModel.ISupportInitialize)numberText).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonSave;
        private Label labelNumber;
        private NumericUpDown numberText;
    }
}
