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
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonBuildings_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormBuildings));
            if (service is FormBuildings form)
            {
                form.ShowDialog();
            }
        }

        private void buttonTechnics_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormTechnics));
            if (service is FormTechnics form)
            {
                form.ShowDialog();
            }
        }

        private void buttonDepartments_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormDepartments));
            if (service is FormDepartments form)
            {
                form.ShowDialog();
            }
        }

        private void buttonSubjects_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormSubjects));
            if (service is FormSubjects form)
            {
                form.ShowDialog();
            }
        }

        private void buttonGroups_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormGroups));
            if (service is FormGroups form)
            {
                form.ShowDialog();
            }
        }

        private void buttonRooms_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormRooms));
            if (service is FormRooms form)
            {
                form.ShowDialog();
            }
        }

        private void buttonTimeTable_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormTimeTable));
            if (service is FormTimeTable form)
            {
                form.ShowDialog();
            }
        }
    }
}
