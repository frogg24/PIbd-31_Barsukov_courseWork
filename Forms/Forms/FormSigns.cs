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
    public partial class FormSigns : Form
    {
        public List<string> Positions { get; private set; } = new();
        public List<string> Names { get; private set; } = new();
        public FormSigns()
        {
            InitializeComponent();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            Positions.Clear();
            Names.Clear();

            foreach (DataGridViewRow row in dataGridViewSigns.Rows)
            {
                if (!row.IsNewRow)
                {
                    var cellValuePos = row.Cells["position"].Value?.ToString();
                    var cellValueName = row.Cells["name"].Value?.ToString();

                    if (cellValuePos != null)
                    {
                        Positions.Add(cellValuePos);
                    }
                    if (cellValueName != null)
                    {
                        Names.Add(cellValueName);
                    }
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
