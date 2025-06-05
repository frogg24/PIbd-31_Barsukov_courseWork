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
    public partial class FormRoomTechnic : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormRoomTechnic> _logger;
        private int? _id;
        private int? _roomId;
        private bool _remove;

        public int Id { set { _id = value; } }
        public int roomId { set { _roomId = value; } }
        public bool remove { set { _remove = value; } }

        public FormRoomTechnic(ILogger<FormRoomTechnic> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма работы с техникой аудитории инициализирована");
        }

        private async void FormRoomTechnic_Load(object sender, EventArgs e)
        {
            try
            {
                _logger.LogInformation("Загрузка списка техники для аудитории (RoomID: {RoomId})", _roomId);
                var technics = await _client.GetFromJsonAsync<List<TechnicBindingModel>>("api/Technic/GetList");
                comboBoxTecs.Items.Clear();
                foreach (TechnicBindingModel build in technics)
                {
                    comboBoxTecs.Items.Add(build.Name.ToString());
                }
                _logger.LogInformation("Загружено {TechnicCount} видов техники", technics.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке списка техники");
                MessageBox.Show("Ошибка загрузки техники", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (numericUpDownQ.Value <= 0 || comboBoxTecs.SelectedIndex == -1)
                {
                    _logger.LogWarning("Попытка сохранения с незаполненными полями");
                    MessageBox.Show("Заполните все поля");
                    return;
                }

                int quantity = Convert.ToInt32(numericUpDownQ.Value);
                string technicName = comboBoxTecs.SelectedItem?.ToString();

                _logger.LogInformation("Сохранение техники. Аудитория: {RoomId}, Техника: '{TechnicName}', Количество: {Quantity}, Действие: {Action}", _roomId, technicName, quantity, _remove ? "Удаление" : "Добавление");

                var technicList = await _client.GetFromJsonAsync<List<TechnicViewModel>>($"api/Technic/GetList?name={technicName}");

                if (technicList == null || technicList.Count == 0)
                {
                    _logger.LogError("Техника не найдена: {TechnicName}", technicName);
                    throw new Exception("Техника не найдена");
                }

                int tecId = technicList[0].Id;
                var roomTec = await _client.GetFromJsonAsync<List<RoomTechnicViewModel>>($"api/Room/GetRoomTechnic?roomId={_roomId}&technicId={tecId}");

                RoomTechnicBindingModel model = new RoomTechnicBindingModel()
                {
                    RoomId = _roomId.Value,
                    TechnicId = tecId,
                };

                HistoryBindingModel history = new HistoryBindingModel()
                {
                    RoomId = _roomId.Value,
                    StartDate = DateTime.Now,
                };

                if (roomTec.Count == 0 && !_remove)
                {
                    model.Quantity = quantity;
                    await _client.PostAsJsonAsync("api/Room/AddRoomTechnic", model);

                    history.Comment = $"Добавлена новая техника: {technicName}; количество: {quantity}";
                    await _client.PostAsJsonAsync("api/History/CreateHistory", history);
                    _logger.LogInformation("Новая техника добавлена в аудиторию");
                }
                else if (roomTec.Count == 0 && _remove)
                {
                    _logger.LogWarning("Попытка удаления несуществующей техники");
                    MessageBox.Show("Такой техники в этой аудитории нет!");
                }
                else if (!_remove)
                {
                    model.Quantity = roomTec[0].Quantity + quantity;
                    model.Id = roomTec[0].Id;
                    await _client.PutAsJsonAsync("api/Room/UpdateRoomTechnics", model);

                    history.Comment = $"Добавлена техника: {technicName}; количество: {quantity}";
                    await _client.PostAsJsonAsync("api/History/CreateHistory", history);
                    _logger.LogInformation("Техника обновлена (добавление)");
                }
                else
                {
                    model.Quantity = roomTec[0].Quantity - quantity;
                    model.Id = roomTec[0].Id;

                    if (model.Quantity > 0)
                    {
                        await _client.PutAsJsonAsync("api/Room/UpdateRoomTechnics", model);
                        history.Comment = $"Убрана техника: {technicName}; количество: {quantity}";
                        _logger.LogInformation("Техника обновлена (удаление части)");
                    }
                    else
                    {
                        await _client.DeleteAsync($"api/Room/DeleteRoomTechnics/{roomTec[0].Id}");
                        history.Comment = $"Убрана вся техника: {technicName}";
                        _logger.LogInformation("Вся техника удалена");
                    }

                    await _client.PostAsJsonAsync("api/History/CreateHistory", history);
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