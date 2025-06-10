namespace Forms
{
    partial class FormMain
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
            buttonBuildings = new Button();
            buttonTechnics = new Button();
            buttonDepartments = new Button();
            buttonSubjects = new Button();
            buttonGroups = new Button();
            buttonRooms = new Button();
            buttonTimeTable = new Button();
            SuspendLayout();
            // 
            // buttonBuildings
            // 
            buttonBuildings.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            buttonBuildings.Location = new Point(12, 10);
            buttonBuildings.Name = "buttonBuildings";
            buttonBuildings.Size = new Size(313, 45);
            buttonBuildings.TabIndex = 0;
            buttonBuildings.Text = "Работа с корпусами";
            buttonBuildings.UseVisualStyleBackColor = true;
            buttonBuildings.Click += buttonBuildings_Click;
            // 
            // buttonTechnics
            // 
            buttonTechnics.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            buttonTechnics.Location = new Point(12, 61);
            buttonTechnics.Name = "buttonTechnics";
            buttonTechnics.Size = new Size(313, 45);
            buttonTechnics.TabIndex = 1;
            buttonTechnics.Text = "Работа с техникой";
            buttonTechnics.UseVisualStyleBackColor = true;
            buttonTechnics.Click += buttonTechnics_Click;
            // 
            // buttonDepartments
            // 
            buttonDepartments.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            buttonDepartments.Location = new Point(12, 112);
            buttonDepartments.Name = "buttonDepartments";
            buttonDepartments.Size = new Size(313, 45);
            buttonDepartments.TabIndex = 2;
            buttonDepartments.Text = "Работа с кафедрами";
            buttonDepartments.UseVisualStyleBackColor = true;
            buttonDepartments.Click += buttonDepartments_Click;
            // 
            // buttonSubjects
            // 
            buttonSubjects.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            buttonSubjects.Location = new Point(12, 163);
            buttonSubjects.Name = "buttonSubjects";
            buttonSubjects.Size = new Size(313, 45);
            buttonSubjects.TabIndex = 3;
            buttonSubjects.Text = "Работа с дисциплинами";
            buttonSubjects.UseVisualStyleBackColor = true;
            buttonSubjects.Click += buttonSubjects_Click;
            // 
            // buttonGroups
            // 
            buttonGroups.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            buttonGroups.Location = new Point(12, 214);
            buttonGroups.Name = "buttonGroups";
            buttonGroups.Size = new Size(313, 45);
            buttonGroups.TabIndex = 4;
            buttonGroups.Text = "Работа с группами";
            buttonGroups.UseVisualStyleBackColor = true;
            buttonGroups.Click += buttonGroups_Click;
            // 
            // buttonRooms
            // 
            buttonRooms.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            buttonRooms.Location = new Point(12, 265);
            buttonRooms.Name = "buttonRooms";
            buttonRooms.Size = new Size(313, 45);
            buttonRooms.TabIndex = 5;
            buttonRooms.Text = "Работа с аудиториями";
            buttonRooms.UseVisualStyleBackColor = true;
            buttonRooms.Click += buttonRooms_Click;
            // 
            // buttonTimeTable
            // 
            buttonTimeTable.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            buttonTimeTable.Location = new Point(12, 316);
            buttonTimeTable.Name = "buttonTimeTable";
            buttonTimeTable.Size = new Size(313, 45);
            buttonTimeTable.TabIndex = 6;
            buttonTimeTable.Text = "Формирование расписания";
            buttonTimeTable.UseVisualStyleBackColor = true;
            buttonTimeTable.Click += buttonTimeTable_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(337, 380);
            Controls.Add(buttonTimeTable);
            Controls.Add(buttonRooms);
            Controls.Add(buttonGroups);
            Controls.Add(buttonSubjects);
            Controls.Add(buttonDepartments);
            Controls.Add(buttonTechnics);
            Controls.Add(buttonBuildings);
            MaximumSize = new Size(355, 427);
            MinimumSize = new Size(355, 427);
            Name = "FormMain";
            Text = "Главная";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonBuildings;
        private Button buttonTechnics;
        private Button buttonDepartments;
        private Button buttonSubjects;
        private Button buttonGroups;
        private Button buttonRooms;
        private Button buttonTimeTable;
    }
}