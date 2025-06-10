namespace Forms
{
    partial class FormDepartment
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
            labelDepartment = new Label();
            textName = new TextBox();
            SuspendLayout();
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(12, 41);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(289, 29);
            buttonSave.TabIndex = 5;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // labelDepartment
            // 
            labelDepartment.AutoSize = true;
            labelDepartment.Location = new Point(12, 9);
            labelDepartment.Name = "labelDepartment";
            labelDepartment.Size = new Size(80, 20);
            labelDepartment.TabIndex = 4;
            labelDepartment.Text = "Название:";
            // 
            // textName
            // 
            textName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textName.Location = new Point(98, 6);
            textName.MaxLength = 300;
            textName.Name = "textName";
            textName.Size = new Size(203, 27);
            textName.TabIndex = 3;
            // 
            // FormDepartment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(314, 83);
            Controls.Add(buttonSave);
            Controls.Add(labelDepartment);
            Controls.Add(textName);
            MaximumSize = new Size(332, 130);
            MinimumSize = new Size(332, 130);
            Name = "FormDepartment";
            Text = "Создание кафедры";
            Load += FormDepartment_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSave;
        private Label labelDepartment;
        private TextBox textName;
    }
}