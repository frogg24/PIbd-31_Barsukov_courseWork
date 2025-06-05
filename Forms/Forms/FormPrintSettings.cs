using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormPrintSettings : Form
    {
        public string SelectedFontStyle { get; private set; }
        public string SelectedFontSize { get; private set; }
        public FormPrintSettings()
        {
            InitializeComponent();
        }

        private void FormPrintSettings_Load(object sender, EventArgs e)
        {
            comboBoxFontStyle.Items.Add("Arial");
            comboBoxFontStyle.Items.Add("Times New Roman");
            comboBoxFontStyle.Items.Add("Verdana");

            comboBoxFontSize.Items.Add("standart");
            comboBoxFontSize.Items.Add("small");
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboBoxFontStyle.SelectedItem != null && comboBoxFontSize.SelectedItem != null)
            {
                SelectedFontStyle = comboBoxFontStyle.SelectedItem.ToString();
                SelectedFontSize = comboBoxFontSize.SelectedItem.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Пожалуйста, запоните все поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
