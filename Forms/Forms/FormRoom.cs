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
    public partial class FormRoom : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormRoom> _logger;
        private int? _id;

        public int Id { set { _id = value; } }

        public FormRoom(ILogger<FormRoom> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма аудитории инициализирована");
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textName.Text) || comboBoxBuildings.SelectedIndex == -1)
                {
                    _logger.LogWarning("Попытка сохранения с незаполненными полями");
                    MessageBox.Show("Заполните все поля корректно");
                    return;
                }

                int name = int.Parse(textName.Text);
                string buildingNumber = comboBoxBuildings.SelectedItem?.ToString();

                _logger.LogInformation("Попытка сохранения аудитории. Номер: {RoomNumber}, Корпус: {BuildingNumber}", name, buildingNumber);

                var buildings = await _client.GetFromJsonAsync<List<BuildingViewModel>>($"api/Building/GetList?number={buildingNumber}");

                if (buildings == null || buildings.Count == 0)
                {
                    _logger.LogError("Корпус не найден: {BuildingNumber}", buildingNumber);
                    throw new Exception("Выбранный корпус не найден");
                }

                int buildId = buildings[0].Id;

                RoomBindingModel newRoom = new RoomBindingModel()
                {
                    Number = name,
                    BuildingId = buildId,
                    Available = false,
                };

                if (_id.HasValue)
                {
                    newRoom.Id = _id.Value;
                    _logger.LogInformation("Обновление аудитории (ID: {RoomId})", _id.Value);
                    await _client.PutAsJsonAsync("api/Room/UpdateRoom", newRoom);
                }
                else
                {
                    _logger.LogInformation("Создание новой аудитории");
                    await _client.PostAsJsonAsync("api/Room/CreateRoom", newRoom);
                }

                MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (FormatException)
            {
                _logger.LogError("Некорректный формат номера аудитории: {RoomNumber}", textName.Text);
                MessageBox.Show("Номер аудитории должен быть числом", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении аудитории");
                MessageBox.Show("Произошла ошибка при сохранении", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void FormRoom_Load(object sender, EventArgs e)
        {
            try
            {
                _logger.LogInformation("Загрузка списка корпусов");
                var buildings = await _client.GetFromJsonAsync<List<BuildingViewModel>>("api/Building/GetList");

                comboBoxBuildings.Items.Clear();
                foreach (var build in buildings)
                {
                    comboBoxBuildings.Items.Add(build.Number.ToString());
                }

                if (_id.HasValue)
                {
                    _logger.LogInformation("Загрузка данных аудитории для редактирования (ID: {RoomId})", _id);
                    var room = await _client.GetFromJsonAsync<List<RoomViewModel>>($"api/Room/GetList?id={_id}");

                    if (room != null && room.Count == 1)
                    {
                        textName.Text = room[0].Number.ToString();
                        string buildingNumber = room[0].BuildingNumber.ToString();
                        comboBoxBuildings.SelectedItem = buildingNumber;
                        _logger.LogInformation("Данные аудитории загружены: Номер {RoomNumber}, Корпус {BuildingNumber}", room[0].Number, buildingNumber);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке данных формы");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}