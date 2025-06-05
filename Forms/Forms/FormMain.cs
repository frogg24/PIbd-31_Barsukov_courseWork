using Microsoft.Extensions.Logging;
using System;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormMain : Form
    {
        private readonly ILogger<FormMain> _logger;

        public FormMain(ILogger<FormMain> logger)
        {
            InitializeComponent();
            _logger = logger;
            _logger.LogInformation("Главная форма инициализирована");
        }

        private void buttonBuildings_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы корпусов");
            var service = Program.ServiceProvider?.GetService(typeof(FormBuildings));
            if (service is FormBuildings form)
            {
                form.ShowDialog();
            }
        }

        private void buttonTechnics_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы техники");
            var service = Program.ServiceProvider?.GetService(typeof(FormTechnics));
            if (service is FormTechnics form)
            {
                form.ShowDialog();
            }
        }

        private void buttonDepartments_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы кафедр");
            var service = Program.ServiceProvider?.GetService(typeof(FormDepartments));
            if (service is FormDepartments form)
            {
                form.ShowDialog();
            }
        }

        private void buttonSubjects_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы дисциплин");
            var service = Program.ServiceProvider?.GetService(typeof(FormSubjects));
            if (service is FormSubjects form)
            {
                form.ShowDialog();
            }
        }

        private void buttonGroups_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы групп");
            var service = Program.ServiceProvider?.GetService(typeof(FormGroups));
            if (service is FormGroups form)
            {
                form.ShowDialog();
            }
        }

        private void buttonRooms_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы аудиторий");
            var service = Program.ServiceProvider?.GetService(typeof(FormRooms));
            if (service is FormRooms form)
            {
                form.ShowDialog();
            }
        }

        private void buttonTimeTable_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы расписания");
            var service = Program.ServiceProvider?.GetService(typeof(FormTimeTable));
            if (service is FormTimeTable form)
            {
                form.ShowDialog();
            }
        }
    }
}