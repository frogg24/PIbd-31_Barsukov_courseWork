namespace Forms
{
    partial class FormRepair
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
            label2 = new Label();
            monthCalendarEnd = new MonthCalendar();
            buttonRepair = new Button();
            monthCalendarStart = new MonthCalendar();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 9);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 1;
            label1.Text = "Дата начала:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(263, 9);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 3;
            label2.Text = "Дата конца:";
            // 
            // monthCalendarEnd
            // 
            monthCalendarEnd.Location = new Point(263, 38);
            monthCalendarEnd.MaxSelectionCount = 1;
            monthCalendarEnd.Name = "monthCalendarEnd";
            monthCalendarEnd.TabIndex = 2;
            // 
            // buttonRepair
            // 
            buttonRepair.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonRepair.Location = new Point(18, 257);
            buttonRepair.Name = "buttonRepair";
            buttonRepair.Size = new Size(437, 49);
            buttonRepair.TabIndex = 4;
            buttonRepair.Text = "Вывести из экспуатации в связи с ремонтом";
            buttonRepair.UseVisualStyleBackColor = true;
            buttonRepair.Click += buttonRepair_Click;
            // 
            // monthCalendarStart
            // 
            monthCalendarStart.Location = new Point(18, 38);
            monthCalendarStart.MaxSelectionCount = 1;
            monthCalendarStart.Name = "monthCalendarStart";
            monthCalendarStart.TabIndex = 0;
            // 
            // FormRepair
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(472, 318);
            Controls.Add(buttonRepair);
            Controls.Add(label2);
            Controls.Add(monthCalendarEnd);
            Controls.Add(label1);
            Controls.Add(monthCalendarStart);
            MaximumSize = new Size(490, 365);
            MinimumSize = new Size(490, 365);
            Name = "FormRepair";
            Text = "Ремонт";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private MonthCalendar monthCalendarEnd;
        private Button buttonRepair;
        private MonthCalendar monthCalendarStart;
    }
}