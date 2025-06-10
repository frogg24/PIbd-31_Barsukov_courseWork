namespace Forms
{
    partial class FormLesson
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
            comboBoxRoom = new ComboBox();
            label2 = new Label();
            comboBoxSubject = new ComboBox();
            buttonSave = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(87, 20);
            label1.TabIndex = 4;
            label1.Text = "Аудитория:";
            // 
            // comboBoxRoom
            // 
            comboBoxRoom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxRoom.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBoxRoom.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBoxRoom.FormattingEnabled = true;
            comboBoxRoom.Location = new Point(117, 6);
            comboBoxRoom.Name = "comboBoxRoom";
            comboBoxRoom.Size = new Size(320, 28);
            comboBoxRoom.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 58);
            label2.Name = "label2";
            label2.Size = new Size(99, 20);
            label2.TabIndex = 6;
            label2.Text = "Дисциплина:";
            // 
            // comboBoxSubject
            // 
            comboBoxSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxSubject.AutoCompleteMode = AutoCompleteMode.Append;
            comboBoxSubject.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBoxSubject.FormattingEnabled = true;
            comboBoxSubject.Location = new Point(117, 55);
            comboBoxSubject.Name = "comboBoxSubject";
            comboBoxSubject.Size = new Size(320, 28);
            comboBoxSubject.TabIndex = 5;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Right;
            buttonSave.Location = new Point(343, 101);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 29);
            buttonSave.TabIndex = 7;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // FormLesson
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(449, 142);
            Controls.Add(buttonSave);
            Controls.Add(label2);
            Controls.Add(comboBoxSubject);
            Controls.Add(label1);
            Controls.Add(comboBoxRoom);
            MaximumSize = new Size(900, 189);
            MinimumSize = new Size(467, 189);
            Name = "FormLesson";
            Text = "Создание кафедры";
            Load += FormLesson_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBoxRoom;
        private Label label2;
        private ComboBox comboBoxSubject;
        private Button buttonSave;
    }
}