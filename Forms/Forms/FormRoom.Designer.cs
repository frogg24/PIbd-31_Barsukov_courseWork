namespace Forms
{
    partial class FormRoom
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
            labelBuilding = new Label();
            labelName = new Label();
            comboBoxBuildings = new ComboBox();
            textName = new NumericUpDown();
            label1 = new Label();
            groupBox1 = new GroupBox();
            textBoxFirstAidKit = new TextBox();
            label19 = new Label();
            textBoxFireExtinguishingSystem = new TextBox();
            label18 = new Label();
            textBoxProtectiveEquipment = new TextBox();
            label17 = new Label();
            textBoxAlarmSystem = new TextBox();
            label16 = new Label();
            textBoxElectricalProtectionSystem = new TextBox();
            label15 = new Label();
            comboBoxCentralizedPipelines = new ComboBox();
            label14 = new Label();
            textBoxSewageSystem = new TextBox();
            label13 = new Label();
            textBoxWaterSupplySystem = new TextBox();
            label12 = new Label();
            textBoxTemperatureAndHumidity = new TextBox();
            label11 = new Label();
            textBoxHeatingSystem = new TextBox();
            label10 = new Label();
            textBoxVentilationSystem = new TextBox();
            label9 = new Label();
            numericUpDownIlluminance = new NumericUpDown();
            label8 = new Label();
            comboBoxLightingType = new ComboBox();
            label7 = new Label();
            numericUpDownMaximumLoad = new NumericUpDown();
            label6 = new Label();
            numericUpDownNumberOfWorkstations = new NumericUpDown();
            label5 = new Label();
            numericUpDownEquipmentArea = new NumericUpDown();
            label4 = new Label();
            numericUpDownTotalArea = new NumericUpDown();
            label3 = new Label();
            comboBoxCategory = new ComboBox();
            label2 = new Label();
            textBoxPurpose = new TextBox();
            buttonImg = new Button();
            ((System.ComponentModel.ISupportInitialize)textName).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownIlluminance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMaximumLoad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownNumberOfWorkstations).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownEquipmentArea).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTotalArea).BeginInit();
            SuspendLayout();
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(261, 777);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(218, 29);
            buttonSave.TabIndex = 9;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // labelBuilding
            // 
            labelBuilding.AutoSize = true;
            labelBuilding.Location = new Point(12, 50);
            labelBuilding.Name = "labelBuilding";
            labelBuilding.Size = new Size(62, 20);
            labelBuilding.TabIndex = 7;
            labelBuilding.Text = "Корпус:";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 9);
            labelName.Name = "labelName";
            labelName.Size = new Size(138, 20);
            labelName.TabIndex = 6;
            labelName.Text = "Номер аудитории:";
            // 
            // comboBoxBuildings
            // 
            comboBoxBuildings.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBoxBuildings.FormattingEnabled = true;
            comboBoxBuildings.Location = new Point(82, 47);
            comboBoxBuildings.Name = "comboBoxBuildings";
            comboBoxBuildings.Size = new Size(397, 28);
            comboBoxBuildings.TabIndex = 11;
            // 
            // textName
            // 
            textName.Location = new Point(156, 7);
            textName.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            textName.Name = "textName";
            textName.Size = new Size(323, 27);
            textName.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 23);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 13;
            label1.Text = "Назначение:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBoxFirstAidKit);
            groupBox1.Controls.Add(label19);
            groupBox1.Controls.Add(textBoxFireExtinguishingSystem);
            groupBox1.Controls.Add(label18);
            groupBox1.Controls.Add(textBoxProtectiveEquipment);
            groupBox1.Controls.Add(label17);
            groupBox1.Controls.Add(textBoxAlarmSystem);
            groupBox1.Controls.Add(label16);
            groupBox1.Controls.Add(textBoxElectricalProtectionSystem);
            groupBox1.Controls.Add(label15);
            groupBox1.Controls.Add(comboBoxCentralizedPipelines);
            groupBox1.Controls.Add(label14);
            groupBox1.Controls.Add(textBoxSewageSystem);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(textBoxWaterSupplySystem);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(textBoxTemperatureAndHumidity);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(textBoxHeatingSystem);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(textBoxVentilationSystem);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(numericUpDownIlluminance);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(comboBoxLightingType);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(numericUpDownMaximumLoad);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(numericUpDownNumberOfWorkstations);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(numericUpDownEquipmentArea);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(numericUpDownTotalArea);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(comboBoxCategory);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBoxPurpose);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 81);
            groupBox1.MaximumSize = new Size(473, 690);
            groupBox1.MinimumSize = new Size(473, 690);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(473, 690);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            // 
            // textBoxFirstAidKit
            // 
            textBoxFirstAidKit.Location = new Point(184, 652);
            textBoxFirstAidKit.MaxLength = 200;
            textBoxFirstAidKit.Name = "textBoxFirstAidKit";
            textBoxFirstAidKit.Size = new Size(283, 27);
            textBoxFirstAidKit.TabIndex = 49;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(6, 655);
            label19.Name = "label19";
            label19.Size = new Size(170, 20);
            label19.TabIndex = 48;
            label19.Text = "Средства оказания ПП:";
            // 
            // textBoxFireExtinguishingSystem
            // 
            textBoxFireExtinguishingSystem.Location = new Point(205, 617);
            textBoxFireExtinguishingSystem.MaxLength = 200;
            textBoxFireExtinguishingSystem.Name = "textBoxFireExtinguishingSystem";
            textBoxFireExtinguishingSystem.Size = new Size(262, 27);
            textBoxFireExtinguishingSystem.TabIndex = 47;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(6, 620);
            label18.Name = "label18";
            label18.Size = new Size(193, 20);
            label18.TabIndex = 46;
            label18.Text = "Средства пожаротушения:";
            // 
            // textBoxProtectiveEquipment
            // 
            textBoxProtectiveEquipment.Location = new Point(224, 586);
            textBoxProtectiveEquipment.MaxLength = 200;
            textBoxProtectiveEquipment.Name = "textBoxProtectiveEquipment";
            textBoxProtectiveEquipment.Size = new Size(243, 27);
            textBoxProtectiveEquipment.TabIndex = 45;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(6, 589);
            label17.Name = "label17";
            label17.Size = new Size(212, 20);
            label17.TabIndex = 44;
            label17.Text = "Предохранительная техника:";
            // 
            // textBoxAlarmSystem
            // 
            textBoxAlarmSystem.Location = new Point(184, 552);
            textBoxAlarmSystem.MaxLength = 200;
            textBoxAlarmSystem.Name = "textBoxAlarmSystem";
            textBoxAlarmSystem.Size = new Size(283, 27);
            textBoxAlarmSystem.TabIndex = 43;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(6, 555);
            label16.Name = "label16";
            label16.Size = new Size(172, 20);
            label16.TabIndex = 42;
            label16.Text = "Система сигнализации:";
            // 
            // textBoxElectricalProtectionSystem
            // 
            textBoxElectricalProtectionSystem.Location = new Point(267, 522);
            textBoxElectricalProtectionSystem.MaxLength = 200;
            textBoxElectricalProtectionSystem.Name = "textBoxElectricalProtectionSystem";
            textBoxElectricalProtectionSystem.Size = new Size(200, 27);
            textBoxElectricalProtectionSystem.TabIndex = 41;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(6, 525);
            label15.Name = "label15";
            label15.Size = new Size(255, 20);
            label15.TabIndex = 40;
            label15.Text = "Система защиты эл. оборудования:";
            // 
            // comboBoxCentralizedPipelines
            // 
            comboBoxCentralizedPipelines.FormattingEnabled = true;
            comboBoxCentralizedPipelines.Items.AddRange(new object[] { "газ", "вакуум", "сжатый воздух", "нет" });
            comboBoxCentralizedPipelines.Location = new Point(275, 488);
            comboBoxCentralizedPipelines.Name = "comboBoxCentralizedPipelines";
            comboBoxCentralizedPipelines.Size = new Size(192, 28);
            comboBoxCentralizedPipelines.TabIndex = 39;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(6, 491);
            label14.Name = "label14";
            label14.Size = new Size(268, 20);
            label14.TabIndex = 38;
            label14.Text = "Наличие централизованых разводок";
            // 
            // textBoxSewageSystem
            // 
            textBoxSewageSystem.Location = new Point(170, 453);
            textBoxSewageSystem.MaxLength = 200;
            textBoxSewageSystem.Name = "textBoxSewageSystem";
            textBoxSewageSystem.Size = new Size(297, 27);
            textBoxSewageSystem.TabIndex = 37;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(6, 456);
            label13.Name = "label13";
            label13.Size = new Size(165, 20);
            label13.TabIndex = 36;
            label13.Text = "Система канализации:";
            // 
            // textBoxWaterSupplySystem
            // 
            textBoxWaterSupplySystem.Location = new Point(194, 420);
            textBoxWaterSupplySystem.MaxLength = 200;
            textBoxWaterSupplySystem.Name = "textBoxWaterSupplySystem";
            textBoxWaterSupplySystem.Size = new Size(273, 27);
            textBoxWaterSupplySystem.TabIndex = 35;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 423);
            label12.Name = "label12";
            label12.Size = new Size(186, 20);
            label12.TabIndex = 34;
            label12.Text = "Система водоснабжения:";
            // 
            // textBoxTemperatureAndHumidity
            // 
            textBoxTemperatureAndHumidity.Location = new Point(218, 385);
            textBoxTemperatureAndHumidity.MaxLength = 200;
            textBoxTemperatureAndHumidity.Name = "textBoxTemperatureAndHumidity";
            textBoxTemperatureAndHumidity.Size = new Size(249, 27);
            textBoxTemperatureAndHumidity.TabIndex = 33;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 388);
            label11.Name = "label11";
            label11.Size = new Size(198, 20);
            label11.TabIndex = 32;
            label11.Text = "Температура и влажность: ";
            // 
            // textBoxHeatingSystem
            // 
            textBoxHeatingSystem.Location = new Point(170, 347);
            textBoxHeatingSystem.MaxLength = 200;
            textBoxHeatingSystem.Name = "textBoxHeatingSystem";
            textBoxHeatingSystem.Size = new Size(297, 27);
            textBoxHeatingSystem.TabIndex = 31;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 350);
            label10.Name = "label10";
            label10.Size = new Size(149, 20);
            label10.TabIndex = 30;
            label10.Text = "Система отопления:";
            // 
            // textBoxVentilationSystem
            // 
            textBoxVentilationSystem.Location = new Point(170, 312);
            textBoxVentilationSystem.MaxLength = 200;
            textBoxVentilationSystem.Name = "textBoxVentilationSystem";
            textBoxVentilationSystem.Size = new Size(297, 27);
            textBoxVentilationSystem.TabIndex = 29;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 315);
            label9.Name = "label9";
            label9.Size = new Size(157, 20);
            label9.TabIndex = 28;
            label9.Text = "Система вентиляции:";
            // 
            // numericUpDownIlluminance
            // 
            numericUpDownIlluminance.Location = new Point(132, 282);
            numericUpDownIlluminance.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericUpDownIlluminance.Name = "numericUpDownIlluminance";
            numericUpDownIlluminance.Size = new Size(335, 27);
            numericUpDownIlluminance.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 284);
            label8.Name = "label8";
            label8.Size = new Size(114, 20);
            label8.TabIndex = 26;
            label8.Text = "Освещенность:";
            // 
            // comboBoxLightingType
            // 
            comboBoxLightingType.FormattingEnabled = true;
            comboBoxLightingType.Items.AddRange(new object[] { "Искусственное", "Естественное", "Искусственное и естественное" });
            comboBoxLightingType.Location = new Point(132, 248);
            comboBoxLightingType.Name = "comboBoxLightingType";
            comboBoxLightingType.Size = new Size(335, 28);
            comboBoxLightingType.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 251);
            label7.Name = "label7";
            label7.Size = new Size(120, 20);
            label7.TabIndex = 24;
            label7.Text = "Вид освещения:";
            // 
            // numericUpDownMaximumLoad
            // 
            numericUpDownMaximumLoad.DecimalPlaces = 1;
            numericUpDownMaximumLoad.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericUpDownMaximumLoad.Location = new Point(283, 215);
            numericUpDownMaximumLoad.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericUpDownMaximumLoad.Name = "numericUpDownMaximumLoad";
            numericUpDownMaximumLoad.Size = new Size(184, 27);
            numericUpDownMaximumLoad.TabIndex = 22;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 217);
            label6.Name = "label6";
            label6.Size = new Size(271, 20);
            label6.TabIndex = 23;
            label6.Text = "Предельная нагрузка на перекрытие:";
            // 
            // numericUpDownNumberOfWorkstations
            // 
            numericUpDownNumberOfWorkstations.Location = new Point(138, 176);
            numericUpDownNumberOfWorkstations.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericUpDownNumberOfWorkstations.Name = "numericUpDownNumberOfWorkstations";
            numericUpDownNumberOfWorkstations.Size = new Size(329, 27);
            numericUpDownNumberOfWorkstations.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 178);
            label5.Name = "label5";
            label5.Size = new Size(115, 20);
            label5.TabIndex = 20;
            label5.Text = "Рабочие места:";
            // 
            // numericUpDownEquipmentArea
            // 
            numericUpDownEquipmentArea.DecimalPlaces = 1;
            numericUpDownEquipmentArea.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericUpDownEquipmentArea.Location = new Point(194, 139);
            numericUpDownEquipmentArea.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericUpDownEquipmentArea.Name = "numericUpDownEquipmentArea";
            numericUpDownEquipmentArea.Size = new Size(273, 27);
            numericUpDownEquipmentArea.TabIndex = 18;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 141);
            label4.Name = "label4";
            label4.Size = new Size(182, 20);
            label4.TabIndex = 19;
            label4.Text = "Площадь оборудования:";
            // 
            // numericUpDownTotalArea
            // 
            numericUpDownTotalArea.DecimalPlaces = 1;
            numericUpDownTotalArea.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericUpDownTotalArea.Location = new Point(138, 101);
            numericUpDownTotalArea.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numericUpDownTotalArea.Name = "numericUpDownTotalArea";
            numericUpDownTotalArea.Size = new Size(329, 27);
            numericUpDownTotalArea.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 103);
            label3.Name = "label3";
            label3.Size = new Size(126, 20);
            label3.TabIndex = 17;
            label3.Text = "Общая площадь:";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Items.AddRange(new object[] { "повышенная взрывопожароопасность", "взрывопожароопасность", "пожароопасность", "умеренная пожароопасность", "пониженная пожароопасность" });
            comboBoxCategory.Location = new Point(113, 60);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(354, 28);
            comboBoxCategory.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 63);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 15;
            label2.Text = "Категория:";
            // 
            // textBoxPurpose
            // 
            textBoxPurpose.Location = new Point(113, 21);
            textBoxPurpose.MaxLength = 200;
            textBoxPurpose.Name = "textBoxPurpose";
            textBoxPurpose.Size = new Size(354, 27);
            textBoxPurpose.TabIndex = 14;
            // 
            // buttonImg
            // 
            buttonImg.Location = new Point(12, 777);
            buttonImg.Name = "buttonImg";
            buttonImg.Size = new Size(218, 29);
            buttonImg.TabIndex = 15;
            buttonImg.Text = "Добавить картинку";
            buttonImg.UseVisualStyleBackColor = true;
            buttonImg.Click += buttonImg_Click;
            // 
            // FormRoom
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(497, 818);
            Controls.Add(buttonImg);
            Controls.Add(groupBox1);
            Controls.Add(textName);
            Controls.Add(comboBoxBuildings);
            Controls.Add(buttonSave);
            Controls.Add(labelBuilding);
            Controls.Add(labelName);
            Name = "FormRoom";
            Text = "Создание аудитории";
            Load += FormRoom_Load;
            ((System.ComponentModel.ISupportInitialize)textName).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownIlluminance).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMaximumLoad).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownNumberOfWorkstations).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownEquipmentArea).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownTotalArea).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonSave;
        private Label labelBuilding;
        private Label labelName;
        private ComboBox comboBoxBuildings;
        private NumericUpDown textName;
        private Label label1;
        private GroupBox groupBox1;
        private Label label2;
        private TextBox textBoxPurpose;
        private ComboBox comboBoxCategory;
        private NumericUpDown numericUpDownTotalArea;
        private Label label3;
        private NumericUpDown numericUpDownEquipmentArea;
        private Label label4;
        private NumericUpDown numericUpDownNumberOfWorkstations;
        private Label label5;
        private NumericUpDown numericUpDownMaximumLoad;
        private Label label6;
        private Label label7;
        private NumericUpDown numericUpDownIlluminance;
        private Label label8;
        private ComboBox comboBoxLightingType;
        private TextBox textBoxVentilationSystem;
        private Label label9;
        private TextBox textBoxHeatingSystem;
        private Label label10;
        private TextBox textBoxTemperatureAndHumidity;
        private Label label11;
        private TextBox textBoxSewageSystem;
        private Label label13;
        private TextBox textBoxWaterSupplySystem;
        private Label label12;
        private ComboBox comboBoxCentralizedPipelines;
        private Label label14;
        private TextBox textBoxElectricalProtectionSystem;
        private Label label15;
        private TextBox textBoxAlarmSystem;
        private Label label16;
        private TextBox textBoxProtectiveEquipment;
        private Label label17;
        private TextBox textBoxFireExtinguishingSystem;
        private Label label18;
        private TextBox textBoxFirstAidKit;
        private Label label19;
        private Button buttonImg;
    }
}