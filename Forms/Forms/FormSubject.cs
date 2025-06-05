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
    public partial class FormSubject : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormSubject> _logger;
        private int? _id;

        public int Id { set { _id = value; } }

        public FormSubject(ILogger<FormSubject> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма предмета инициализирована");
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textName.Text))
                {
                    _logger.LogWarning("Попытка сохранения предмета с пустым названием");
                    MessageBox.Show("Заполните все поля");
                    return;
                }

                string name = textName.Text;
                _logger.LogInformation("Сохранение предмета: {SubjectName}", name);

                SubjectBindingModel newSubject = new SubjectBindingModel()
                {
                    Title = name
                };

                if (_id.HasValue)
                {
                    newSubject.Id = _id.Value;
                    _logger.LogInformation("Обновление предмета (ID: {SubjectId})", _id.Value);
                    await _client.PutAsJsonAsync("api/Subject/UpdateSubject", newSubject);
                }
                else
                {
                    _logger.LogInformation("Создание нового предмета");
                    await _client.PostAsJsonAsync("api/Subject/CreateSubject", newSubject);
                }

                MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении предмета");
                MessageBox.Show("Произошла ошибка при сохранении", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void FormSubject_Load(object sender, EventArgs e)
        {
            if (_id.HasValue)
            {
                try
                {
                    _logger.LogInformation("Загрузка данных предмета (ID: {SubjectId})", _id);
                    var subjects = await _client.GetFromJsonAsync<List<SubjectViewModel>>($"api/Subject/GetList?id={_id}");

                    if (subjects != null && subjects.Count == 1)
                    {
                        textName.Text = subjects[0].Title.ToString();
                        _logger.LogInformation("Данные предмета загружены: {SubjectName}", subjects[0].Title);
                    }
                    else
                    {
                        _logger.LogWarning("Предмет с ID {SubjectId} не найден", _id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при загрузке данных предмета");
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                _logger.LogInformation("Открыта форма для создания нового предмета");
            }
        }
    }
}