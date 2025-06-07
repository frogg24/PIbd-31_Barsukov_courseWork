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
    public partial class FormDateAv : Form
    {
        public DateTime date { get; private set; }
        public FormDateAv()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            date = monthCalendar.SelectionStart;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
