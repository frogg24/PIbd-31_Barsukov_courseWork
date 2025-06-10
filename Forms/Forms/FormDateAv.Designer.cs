namespace Forms
{
    partial class FormDateAv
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
            monthCalendar = new MonthCalendar();
            buttonSave = new Button();
            SuspendLayout();
            // 
            // monthCalendar
            // 
            monthCalendar.Location = new Point(18, 18);
            monthCalendar.MaxSelectionCount = 1;
            monthCalendar.Name = "monthCalendar";
            monthCalendar.TabIndex = 0;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(18, 237);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(192, 34);
            buttonSave.TabIndex = 1;
            buttonSave.Text = "Подтвердить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // FormDateAv
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(224, 287);
            Controls.Add(buttonSave);
            Controls.Add(monthCalendar);
            MaximumSize = new Size(242, 334);
            MinimumSize = new Size(242, 334);
            Name = "FormDateAv";
            Text = "FormDateAv";
            ResumeLayout(false);
        }

        #endregion

        private MonthCalendar monthCalendar;
        private Button buttonSave;
    }
}