namespace Forms
{
    partial class FormTechnic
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
            labelTechnic = new Label();
            buttonSave = new Button();
            label1 = new Label();
            richTextBox1 = new RichTextBox();
            SuspendLayout();
            // 
            // textName
            // 
            textName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textName.Location = new Point(137, 16);
            textName.MaxLength = 200;
            textName.Name = "textName";
            textName.Size = new Size(164, 27);
            textName.TabIndex = 0;
            // 
            // labelTechnic
            // 
            labelTechnic.AutoSize = true;
            labelTechnic.Location = new Point(12, 19);
            labelTechnic.Name = "labelTechnic";
            labelTechnic.Size = new Size(119, 20);
            labelTechnic.TabIndex = 1;
            labelTechnic.Text = "Наименование:";
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonSave.Location = new Point(12, 227);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(289, 29);
            buttonSave.TabIndex = 2;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 65);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 4;
            label1.Text = "Описание:";
            // 
            // richTextBox1
            // 
            richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox1.Location = new Point(12, 88);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(289, 133);
            richTextBox1.TabIndex = 5;
            richTextBox1.Text = "";
            // 
            // FormTechnic
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(318, 268);
            Controls.Add(richTextBox1);
            Controls.Add(label1);
            Controls.Add(buttonSave);
            Controls.Add(labelTechnic);
            Controls.Add(textName);
            MinimumSize = new Size(336, 315);
            Name = "FormTechnic";
            Text = "Создание техники";
            Load += FormTechnic_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textName;
        private Label labelTechnic;
        private Button buttonSave;
        private Label label1;
        private RichTextBox richTextBox1;
    }
}