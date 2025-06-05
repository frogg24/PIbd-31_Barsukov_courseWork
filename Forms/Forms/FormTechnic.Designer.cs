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
            SuspendLayout();
            // 
            // textName
            // 
            textName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textName.Location = new Point(137, 16);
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
            buttonSave.Location = new Point(12, 51);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(289, 29);
            buttonSave.TabIndex = 2;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // FormTechnic
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(318, 93);
            Controls.Add(buttonSave);
            Controls.Add(labelTechnic);
            Controls.Add(textName);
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
    }
}