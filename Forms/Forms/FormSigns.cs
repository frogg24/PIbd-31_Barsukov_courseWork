using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormSigns : Form
    {
        private readonly ILogger<FormSigns> _logger;
        public List<string> Positions { get; private set; } = new();
        public List<string> Names { get; private set; } = new();

        public FormSigns(ILogger<FormSigns> logger)
        {
            InitializeComponent();
            _logger = logger;
            _logger.LogInformation("Форма подписей инициализирована");
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            try
            {
                _logger.LogInformation("Начало обработки подписей");
                Positions.Clear();
                Names.Clear();

                int validRows = 0;
                foreach (DataGridViewRow row in dataGridViewSigns.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var cellValuePos = row.Cells["position"].Value?.ToString();
                        var cellValueName = row.Cells["name"].Value?.ToString();

                        if (cellValuePos != null)
                        {
                            Positions.Add(cellValuePos);
                            _logger.LogDebug("Добавлена должность: {Position}", cellValuePos);
                        }
                        if (cellValueName != null)
                        {
                            Names.Add(cellValueName);
                            _logger.LogDebug("Добавлено имя: {Name}", cellValueName);
                        }

                        if (cellValuePos != null || cellValueName != null)
                        {
                            validRows++;
                        }
                    }
                }

                _logger.LogInformation("Обработано {ValidRows} подписей из {TotalRows} строк", validRows, dataGridViewSigns.Rows.Count - 1);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обработке подписей");
                MessageBox.Show("Произошла ошибка при обработке данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}