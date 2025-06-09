using Contracts.BindingModels;
using Contracts.ViewModels;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormTechnic : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormTechnic> _logger;
        private int? _id;

        public int Id { set { _id = value; } }

        public FormTechnic(ILogger<FormTechnic> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма работы с техникой инициализирована");
        }

        private async void FormTechnic_Load(object sender, EventArgs e)
        {
            if (_id.HasValue)
            {
                try
                {
                    _logger.LogInformation("Загрузка данных техники (ID: {TechnicId})", _id);
                    var technics = await _client.GetFromJsonAsync<List<TechnicViewModel>>($"api/Technic/GetList?id={_id}");

                    if (technics != null && technics.Count == 1)
                    {
                        textName.Text = technics[0].Name.ToString();
                        richTextBox1.Text = technics[0].Description;
                        _logger.LogInformation("Данные техники загружены: {TechnicName}", technics[0].Name);
                    }
                    else
                    {
                        _logger.LogWarning("Техника с ID {TechnicId} не найдена", _id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при загрузке данных техники");
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                _logger.LogInformation("Открыта форма для создания новой техники");
            }
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textName.Text))
                {
                    _logger.LogWarning("Попытка сохранения с пустым названием техники");
                    MessageBox.Show("Заполните все поля");
                    return;
                }

                string name = textName.Text;
                _logger.LogInformation("Сохранение техники: {TechnicName}", name);

                TechnicBindingModel newTechnic = new TechnicBindingModel()
                {
                    Name = name,
                };
                if (richTextBox1.Text.Length > 0)
                {
                    newTechnic.Description = richTextBox1.Text;
                }
                if (_id.HasValue)
                {
                    newTechnic.Id = _id.Value;
                    _logger.LogInformation("Обновление техники (ID: {TechnicId})", _id.Value);
                    await _client.PutAsJsonAsync("api/Technic/UpdateTechnic", newTechnic);
                }
                else
                {
                    _logger.LogInformation("Создание новой техники");
                    await _client.PostAsJsonAsync("api/Technic/CreateTechnic", newTechnic);
                }

                MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении техники");
                MessageBox.Show("Произошла ошибка при сохранении", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}