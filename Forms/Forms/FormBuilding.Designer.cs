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
            numberText = new TextBox();
            buttonSave = new Button();
            SuspendLayout();
            // 
            // numberText
            // 
            numberText.Location = new Point(12, 12);
            numberText.Name = "numberText";
            numberText.Size = new Size(144, 27);
            numberText.TabIndex = 0;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(12, 45);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(144, 29);
            buttonSave.TabIndex = 1;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // FormBuilding
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonSave);
            Controls.Add(numberText);
            Name = "FormBuilding";
            Text = "Form1";
            Load += FormBuilding_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox numberText;
        private Button buttonSave;
    }
}
