using Contracts.BindingModels;
using Contracts.ViewModels;
using Database.Models;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Forms
{
    public partial class FormBuilding : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger _logger;
        private int? _id;

        public int Id { set { _id = value; } }
        public FormBuilding(ILogger<FormMain> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма создания/редактирования корпуса инициализирована");
        }

        private async void FormBuilding_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Начало загрузки формы корпуса (ID: {BuildingId})", _id);

            if (_id.HasValue)
            {
                try
                {
                    var buildings = await _client.GetFromJsonAsync<List<BuildingViewModel>>($"api/Building/GetList?id={_id}");
                    if (buildings != null && buildings.Count == 1)
                    {
                        numberText.Text = buildings[0].Number.ToString();
                        _logger.LogInformation("Успешно загружены данные корпуса (ID: {BuildingId}, Номер: {BuildingNumber})", _id, buildings[0].Number);
                    }
                    else
                    {
                        _logger.LogWarning("Не найдены данные корпуса для ID: {BuildingId}", _id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при загрузке данных корпуса (ID: {BuildingId})", _id);
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                _logger.LogInformation("Открыта форма для создания нового корпуса");
            }
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Начало обработки сохранения корпуса");

            int number = 0;
            if (string.IsNullOrWhiteSpace(numberText.Text))
            {
                _logger.LogWarning("Попытка сохранения с пустыми полями");
                MessageBox.Show("Заполните все поля");
                return;
            }

            try
            {
                number = int.Parse(numberText.Text);
                _logger.LogInformation("Парсинг номера корпуса успешен: {BuildingNumber}", number);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка парсинга номера корпуса: {InputText}", numberText.Text);
                MessageBox.Show("В номере корпуса могуть присутствовать только цифры");
                return;
            }

            BuildingBindingModel newBuilding = new BuildingBindingModel()
            {
                Number = number
            };

            try
            {
                if (_id.HasValue)
                {
                    newBuilding.Id = _id.Value;
                    _logger.LogInformation("Отправка запроса на обновление корпуса (ID: {BuildingId}, Номер: {BuildingNumber})", _id.Value, number);
                    await _client.PutAsJsonAsync("api/Building/UpdateBuilding", newBuilding);
                }
                else
                {
                    _logger.LogInformation("Отправка запроса на создание корпуса (Номер: {BuildingNumber})", number);
                    await _client.PostAsJsonAsync("api/Building/CreateBuilding", newBuilding);
                }

                _logger.LogInformation("Сохранение корпуса завершено успешно");
                MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении корпуса (ID: {BuildingId}, Номер: {BuildingNumber})", _id, number);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}