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
        private bool? _av;
        private string? _img;

        public int Id { set { _id = value; } }
        public bool av { set { _av = value; } }
        public string img { set { _img = value; } }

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
                    Purpose = textBoxPurpose.Text,
                    Category = comboBoxCategory.SelectedItem?.ToString(),
                    TotalArea = (double)numericUpDownTotalArea.Value,
                    EquipmentArea = (double)numericUpDownEquipmentArea.Value,
                    NumberOfWorkstations = (int)numericUpDownNumberOfWorkstations.Value,
                    MaximumLoad = (double)numericUpDownMaximumLoad.Value,
                    LightingType = comboBoxLightingType.SelectedItem?.ToString(),
                    Illuminance = (double)numericUpDownIlluminance.Value,
                    VentilationSystem = textBoxVentilationSystem.Text,
                    HeatingSystem = textBoxHeatingSystem.Text,
                    TemperatureAndHumidity = textBoxTemperatureAndHumidity.Text,
                    WaterSupplySystem = textBoxWaterSupplySystem.Text,
                    SewageSystem = textBoxSewageSystem.Text,
                    CentralizedPipelines = comboBoxCentralizedPipelines.SelectedItem?.ToString(),
                    ElectricalProtectionSystem = textBoxElectricalProtectionSystem.Text,
                    AlarmSystem = textBoxAlarmSystem.Text,
                    ProtectiveEquipment = textBoxProtectiveEquipment.Text,
                    FireExtinguishingSystem = textBoxFireExtinguishingSystem.Text,
                    FirstAidKit = textBoxFirstAidKit.Text,
                    ImageString = _img,
                };

                if (_id.HasValue)
                {
                    newRoom.Id = _id.Value;
                    newRoom.Available = _av.Value;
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

                        textBoxPurpose.Text = room[0].Purpose ?? string.Empty;
                        textBoxVentilationSystem.Text = room[0].VentilationSystem ?? string.Empty;
                        textBoxHeatingSystem.Text = room[0].HeatingSystem ?? string.Empty;
                        textBoxTemperatureAndHumidity.Text = room[0].TemperatureAndHumidity ?? string.Empty;
                        textBoxWaterSupplySystem.Text = room[0].WaterSupplySystem ?? string.Empty;
                        textBoxSewageSystem.Text = room[0].SewageSystem ?? string.Empty;
                        textBoxElectricalProtectionSystem.Text = room[0].ElectricalProtectionSystem ?? string.Empty;
                        textBoxAlarmSystem.Text = room[0].AlarmSystem ?? string.Empty;
                        textBoxProtectiveEquipment.Text = room[0].ProtectiveEquipment ?? string.Empty;
                        textBoxFireExtinguishingSystem.Text = room[0].FireExtinguishingSystem ?? string.Empty;
                        textBoxFirstAidKit.Text = room[0].FirstAidKit ?? string.Empty;

                        comboBoxCategory.SelectedItem = room[0].Category ?? string.Empty;
                        comboBoxLightingType.SelectedItem = room[0].LightingType ?? string.Empty;
                        comboBoxCentralizedPipelines.SelectedItem = room[0].CentralizedPipelines ?? string.Empty;

                        numericUpDownTotalArea.Value = room[0].TotalArea.HasValue ? (decimal)room[0].TotalArea.Value : 0;
                        numericUpDownEquipmentArea.Value = room[0].EquipmentArea.HasValue ? (decimal)room[0].EquipmentArea.Value : 0;
                        numericUpDownNumberOfWorkstations.Value = room[0].NumberOfWorkstations.HasValue ? (decimal)room[0].NumberOfWorkstations.Value : 0;
                        numericUpDownMaximumLoad.Value = room[0].MaximumLoad.HasValue ? (decimal)room[0].MaximumLoad.Value : 0;
                        numericUpDownIlluminance.Value = room[0].Illuminance.HasValue ? (decimal)room[0].Illuminance.Value : 0;

                        _logger.LogInformation("Все данные аудитории успешно загружены.");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке данных формы");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void buttonImg_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.bmp;*.jpg;*.jpeg;*.png)|*.bmp;*.jpg;*.jpeg;*.png";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = openFileDialog.FileName;
                        byte[] imageBytes = File.ReadAllBytes(filePath);
                        string base64String = Convert.ToBase64String(imageBytes);

                        _img = base64String;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при обработке изображения: " + ex.Message);
                    }
                }
            }

            MessageBox.Show("Изображение сохранено!", "", MessageBoxButtons.OK);
        }
    }
}