using BusinessLogic;
using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.Other;
using Contracts.ViewModels;
using Database.Models;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http.Json;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Forms
{
    public partial class FormRooms : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormRooms> _logger;

        public FormRooms(ILogger<FormRooms> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма списка аудиторий инициализирована");
        }

        private void FormRooms_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Загрузка формы списка аудиторий");
            LoadData();
        }

        private void RightColumn()
        {
            var availableColumnIndex = dataGridViewRooms.Columns["available"].Index;

            if (dataGridViewRooms.Columns.Contains("available"))
            {
                dataGridViewRooms.Columns.Remove("available");

                if (dataGridViewRooms.Columns.Contains("availableString"))
                {
                    return;
                }

                var newColumn = new DataGridViewTextBoxColumn
                {
                    Name = "availableString",
                    HeaderText = "Эксплуатация",
                    DataPropertyName = "availableString",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    ReadOnly = true
                };

                dataGridViewRooms.Columns.Insert(availableColumnIndex, newColumn);

                dataGridViewRooms.CellFormatting += (sender, e) =>
                {
                    if (e.ColumnIndex == dataGridViewRooms.Columns["availableString"].Index && e.RowIndex >= 0)
                    {
                        if (dataGridViewRooms.Rows[e.RowIndex].DataBoundItem is RoomViewModel room)
                        {
                            e.Value = room.Available ? "В эксплуатации" : "Выведено из эксплуатации";
                            e.FormattingApplied = true;
                        }
                    }
                };
            }
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogInformation("Загрузка данных аудиторий");
                var rooms = await _client.GetFromJsonAsync<List<RoomViewModel>>("api/Room/GetList");
                var histories = await _client.GetFromJsonAsync<List<HistoryViewModel>>("api/History/GetList");

                if (rooms != null)
                {
                    dataGridViewRooms.DataSource = rooms;
                    dataGridViewRooms.Columns["number"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewRooms.Columns["available"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewRooms.Columns["available"].ReadOnly = true;
                    dataGridViewRooms.Columns["buildingid"].Visible = false;

                    dataGridViewRooms.Columns["id"].Visible = false;
                    dataGridViewRooms.Columns["Purpose"].Visible = false;
                    dataGridViewRooms.Columns["Category"].Visible = false;
                    dataGridViewRooms.Columns["TotalArea"].Visible = false;
                    dataGridViewRooms.Columns["EquipmentArea"].Visible = false;
                    dataGridViewRooms.Columns["NumberOfWorkstations"].Visible = false;
                    dataGridViewRooms.Columns["MaximumLoad"].Visible = false;
                    dataGridViewRooms.Columns["LightingType"].Visible = false;
                    dataGridViewRooms.Columns["Illuminance"].Visible = false;
                    dataGridViewRooms.Columns["VentilationSystem"].Visible = false;
                    dataGridViewRooms.Columns["HeatingSystem"].Visible = false;
                    dataGridViewRooms.Columns["TemperatureAndHumidity"].Visible = false;
                    dataGridViewRooms.Columns["WaterSupplySystem"].Visible = false;
                    dataGridViewRooms.Columns["SewageSystem"].Visible = false;
                    dataGridViewRooms.Columns["CentralizedPipelines"].Visible = false;
                    dataGridViewRooms.Columns["ElectricalProtectionSystem"].Visible = false;
                    dataGridViewRooms.Columns["AlarmSystem"].Visible = false;
                    dataGridViewRooms.Columns["ProtectiveEquipment"].Visible = false;
                    dataGridViewRooms.Columns["FireExtinguishingSystem"].Visible = false;
                    dataGridViewRooms.Columns["FirstAidKit"].Visible = false;
                    dataGridViewRooms.Columns["DisplayString"].Visible = false;
                    dataGridViewRooms.Columns["ImageString"].Visible = false;

                    dataGridViewRooms.Columns["buildingnumber"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;



                    RightColumn();

                    checkedListBoxAva.Items.Clear();
                    checkedListBoxBuilds.Items.Clear();
                    checkedListBoxAva.Items.Add("Выведено из эксплуатации");
                    checkedListBoxAva.Items.Add("В эксплуатации");

                    foreach (var room in rooms)
                    {
                        if (!checkedListBoxBuilds.Items.Contains(room.BuildingNumber))
                        {
                            checkedListBoxBuilds.Items.Add(room.BuildingNumber);
                        }
                    }

                    _logger.LogInformation("Загружено {RoomCount} аудиторий", rooms.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке данных аудиторий");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы добавления аудитории");
            var service = Program.ServiceProvider?.GetService(typeof(FormRoom));
            if (service is FormRoom form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _logger.LogInformation("Аудитория успешно добавлена");
                    LoadData();
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
                bool av = dataGridViewRooms.SelectedRows[0].Cells["availableString"].FormattedValue.ToString() == "В эксплуатации" ? true : false;
                string img = dataGridViewRooms.SelectedRows[0].Cells["ImageString"].Value == null ? "" : dataGridViewRooms.SelectedRows[0].Cells["ImageString"].Value.ToString();
                _logger.LogInformation("Открытие формы редактирования аудитории (ID: {RoomId})", id);

                var service = Program.ServiceProvider?.GetService(typeof(FormRoom));
                if (service is FormRoom form)
                {
                    form.Id = id;
                    form.av = av;
                    form.img = img;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _logger.LogInformation("Аудитория (ID: {RoomId}) успешно обновлена", id);
                        LoadData();
                    }
                }
            }
            else
            {
                _logger.LogWarning("Попытка редактирования без выбранной аудитории");
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);

                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _logger.LogInformation("Попытка удаления аудитории (ID: {RoomId})", id);

                    try
                    {
                        await _client.DeleteAsync($"api/Room/DeleteRoom/{id}");
                        _logger.LogInformation("Аудитория (ID: {RoomId}) успешно удалена", id);
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Ошибка при удалении аудитории (ID: {RoomId})", id);
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    _logger.LogInformation("Удаление аудитории (ID: {RoomId}) отменено пользователем", id);
                }
            }
            else
            {
                _logger.LogWarning("Попытка удаления без выбранной аудитории");
            }
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                _logger.LogInformation("Поиск с пустым запросом - загрузка полного списка");
                LoadData();
                return;
            }

            string req = textBoxSearch.Text;
            _logger.LogInformation("Поиск аудиторий по номеру: {SearchQuery}", req);

            try
            {
                var rooms = await _client.GetFromJsonAsync<List<RoomViewModel>>($"api/Room/GetList?number={req}");
                dataGridViewRooms.DataSource = rooms;
                RightColumn();
                _logger.LogInformation("Найдено {RoomCount} аудиторий по запросу '{SearchQuery}'", rooms?.Count ?? 0, req);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске аудиторий");
                MessageBox.Show("Что-то не то", "Ошибка", MessageBoxButtons.OK);
            }
        }

        private async void buttonFilter_Click(object sender, EventArgs e)
        {
            try
            {
                _logger.LogInformation("Применение фильтров к списку аудиторий");

                var builds = await _client.GetFromJsonAsync<List<BuildingViewModel>>("api/Building/GetList");
                var rooms = await _client.GetFromJsonAsync<List<RoomViewModel>>("api/Room/GetList");

                if (builds == null || rooms == null) return;

                var selectedBuildNumbers = new List<string>();
                foreach (var item in checkedListBoxBuilds.CheckedItems)
                {
                    selectedBuildNumbers.Add(item.ToString());
                }

                var buildingFilter = selectedBuildNumbers.Any()
                    ? builds.Where(b => selectedBuildNumbers.Contains(b.Number.ToString())).ToList()
                    : builds;

                var buildingIds = buildingFilter.Select(b => b.Id).ToList();

                var selectedStatuses = new List<bool>();
                foreach (var item in checkedListBoxAva.CheckedItems)
                {
                    switch (item.ToString())
                    {
                        case "В эксплуатации":
                            selectedStatuses.Add(true);
                            break;
                        case "Выведено из эксплуатации":
                            selectedStatuses.Add(false);
                            break;
                    }
                }

                var statusFilter = selectedStatuses.Any()
                    ? selectedStatuses
                    : new List<bool> { true, false };

                var filteredRooms = rooms
                    .Where(r => buildingIds.Contains(r.BuildingId))
                    .Where(r => statusFilter.Contains(r.Available))
                    .ToList();

                dataGridViewRooms.DataSource = filteredRooms;
                RightColumn();
                _logger.LogInformation("Применены фильтры: здания - {BuildingCount}, статусы - {StatusCount}. Результатов: {FilteredCount}",
                    selectedBuildNumbers.Count, selectedStatuses.Count, filteredRooms.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при фильтрации аудиторий");
                MessageBox.Show(ex.Message, "Ошибка фильтрации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonAv_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count != 1) return;

            int Id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
            int num = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
            int bId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingId"].Value);
            int bN = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingNumber"].Value);

            if (dataGridViewRooms.SelectedRows[0].Cells["availableString"].FormattedValue.ToString() == "В эксплуатации")
            {
                _logger.LogWarning("Попытка ввода в эксплуатацию уже эксплуатируемой аудитории {RoomNumber}-{BuildingNumber}", num, bN);
                MessageBox.Show("Аудитория уже в эксплуатации", "", MessageBoxButtons.OK);
                return;
            }

            //выбор даты
            DateTime date = DateTime.Now;
            var service1 = Program.ServiceProvider?.GetService(typeof(FormDateAv));
            if (service1 is FormDateAv form1)
            {
                if (form1.ShowDialog() == DialogResult.OK)
                {
                    date = form1.date;
                }
            }

            try
            {
                RoomBindingModel newRoom = new RoomBindingModel()
                {
                    Id = Id,
                    Number = num,
                    Available = true,
                    BuildingId = bId,

                    Purpose = dataGridViewRooms.SelectedRows[0].Cells["Purpose"]?.Value?.ToString() ?? string.Empty,
                    Category = dataGridViewRooms.SelectedRows[0].Cells["Category"]?.Value?.ToString() ?? string.Empty,

                    TotalArea = dataGridViewRooms.SelectedRows[0].Cells["TotalArea"]?.Value is double totalArea ? totalArea : 0.0,
                    EquipmentArea = dataGridViewRooms.SelectedRows[0].Cells["EquipmentArea"]?.Value is double equipmentArea ? equipmentArea : 0.0,
                    NumberOfWorkstations = dataGridViewRooms.SelectedRows[0].Cells["NumberOfWorkstations"]?.Value is int numberOfWorkstations ? numberOfWorkstations : 0,
                    MaximumLoad = dataGridViewRooms.SelectedRows[0].Cells["MaximumLoad"]?.Value is double maximumLoad ? maximumLoad : 0.0,

                    LightingType = dataGridViewRooms.SelectedRows[0].Cells["VentilationSystem"]?.Value?.ToString() ?? string.Empty,

                    Illuminance = dataGridViewRooms.SelectedRows[0].Cells["Illuminance"]?.Value is double illuminance ? illuminance : 0.0,

                    VentilationSystem = dataGridViewRooms.SelectedRows[0].Cells["VentilationSystem"]?.Value?.ToString() ?? string.Empty,
                    HeatingSystem = dataGridViewRooms.SelectedRows[0].Cells["HeatingSystem"]?.Value?.ToString() ?? string.Empty,
                    TemperatureAndHumidity = dataGridViewRooms.SelectedRows[0].Cells["TemperatureAndHumidity"]?.Value?.ToString() ?? string.Empty,
                    WaterSupplySystem = dataGridViewRooms.SelectedRows[0].Cells["WaterSupplySystem"]?.Value?.ToString() ?? string.Empty,
                    SewageSystem = dataGridViewRooms.SelectedRows[0].Cells["SewageSystem"]?.Value?.ToString() ?? string.Empty,
                    CentralizedPipelines = dataGridViewRooms.SelectedRows[0].Cells["CentralizedPipelines"]?.Value?.ToString() ?? string.Empty,
                    ElectricalProtectionSystem = dataGridViewRooms.SelectedRows[0].Cells["ElectricalProtectionSystem"]?.Value?.ToString() ?? string.Empty,
                    AlarmSystem = dataGridViewRooms.SelectedRows[0].Cells["AlarmSystem"]?.Value?.ToString() ?? string.Empty,
                    ProtectiveEquipment = dataGridViewRooms.SelectedRows[0].Cells["ProtectiveEquipment"]?.Value?.ToString() ?? string.Empty,
                    FireExtinguishingSystem = dataGridViewRooms.SelectedRows[0].Cells["FireExtinguishingSystem"]?.Value?.ToString() ?? string.Empty,
                    FirstAidKit = dataGridViewRooms.SelectedRows[0].Cells["FirstAidKit"]?.Value?.ToString() ?? string.Empty,

                    ImageString = dataGridViewRooms.SelectedRows[0].Cells["ImageString"]?.Value?.ToString() ?? string.Empty,
                };

                var response = await _client.PutAsJsonAsync("api/Room/UpdateRoom", newRoom);

                if (response.IsSuccessStatusCode)
                {
                    HistoryBindingModel his = new HistoryBindingModel()
                    {
                        StartDate = date,
                        Comment = $"Изменение записи об аудитории: {bN}-{num}, введена в эксплуатацию",
                        RoomId = Id
                    };
                    await _client.PostAsJsonAsync("api/History/CreateHistory", his);
                }
                _logger.LogInformation("Аудитория {RoomNumber}-{BuildingNumber} (ID: {RoomId}) введена в эксплуатацию", num, bN, Id);

                CreateDoc(Id, num, bN, 1, date);
                LoadData();
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при вводе аудитории в эксплуатацию");
                MessageBox.Show("Ошибка при обновлении статуса аудитории", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonNotAv_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count != 1) return;

            int Id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
            int num = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
            int bId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingId"].Value);
            int bN = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingNumber"].Value);

            if (dataGridViewRooms.SelectedRows[0].Cells["availableString"].FormattedValue.ToString() == "Выведено из эксплуатации")
            {
                _logger.LogWarning("Попытка вывода из эксплуатации уже неэксплуатируемой аудитории {RoomNumber}-{BuildingNumber}", num, bN);
                MessageBox.Show("Аудитория уже выведена из эксплуатации", "", MessageBoxButtons.OK);
                return;
            }

            //выбор даты
            DateTime date = DateTime.Now;
            var service1 = Program.ServiceProvider?.GetService(typeof(FormDateAv));
            if (service1 is FormDateAv form1)
            {
                if (form1.ShowDialog() == DialogResult.OK)
                {
                    date = form1.date;
                }
            }

            try
            {
                RoomBindingModel newRoom = new RoomBindingModel()
                {
                    Id = Id,
                    Number = num,
                    Available = false,
                    BuildingId = bId,

                    Purpose = dataGridViewRooms.SelectedRows[0].Cells["Purpose"]?.Value?.ToString() ?? string.Empty,
                    Category = dataGridViewRooms.SelectedRows[0].Cells["Category"]?.Value?.ToString() ?? string.Empty,

                    TotalArea = dataGridViewRooms.SelectedRows[0].Cells["TotalArea"]?.Value is double totalArea ? totalArea : 0.0,
                    EquipmentArea = dataGridViewRooms.SelectedRows[0].Cells["EquipmentArea"]?.Value is double equipmentArea ? equipmentArea : 0.0,
                    NumberOfWorkstations = dataGridViewRooms.SelectedRows[0].Cells["NumberOfWorkstations"]?.Value is int numberOfWorkstations ? numberOfWorkstations : 0,
                    MaximumLoad = dataGridViewRooms.SelectedRows[0].Cells["MaximumLoad"]?.Value is double maximumLoad ? maximumLoad : 0.0,

                    LightingType = dataGridViewRooms.SelectedRows[0].Cells["VentilationSystem"]?.Value?.ToString() ?? string.Empty,

                    Illuminance = dataGridViewRooms.SelectedRows[0].Cells["Illuminance"]?.Value is double illuminance ? illuminance : 0.0,

                    VentilationSystem = dataGridViewRooms.SelectedRows[0].Cells["VentilationSystem"]?.Value?.ToString() ?? string.Empty,
                    HeatingSystem = dataGridViewRooms.SelectedRows[0].Cells["HeatingSystem"]?.Value?.ToString() ?? string.Empty,
                    TemperatureAndHumidity = dataGridViewRooms.SelectedRows[0].Cells["TemperatureAndHumidity"]?.Value?.ToString() ?? string.Empty,
                    WaterSupplySystem = dataGridViewRooms.SelectedRows[0].Cells["WaterSupplySystem"]?.Value?.ToString() ?? string.Empty,
                    SewageSystem = dataGridViewRooms.SelectedRows[0].Cells["SewageSystem"]?.Value?.ToString() ?? string.Empty,
                    CentralizedPipelines = dataGridViewRooms.SelectedRows[0].Cells["CentralizedPipelines"]?.Value?.ToString() ?? string.Empty,
                    ElectricalProtectionSystem = dataGridViewRooms.SelectedRows[0].Cells["ElectricalProtectionSystem"]?.Value?.ToString() ?? string.Empty,
                    AlarmSystem = dataGridViewRooms.SelectedRows[0].Cells["AlarmSystem"]?.Value?.ToString() ?? string.Empty,
                    ProtectiveEquipment = dataGridViewRooms.SelectedRows[0].Cells["ProtectiveEquipment"]?.Value?.ToString() ?? string.Empty,
                    FireExtinguishingSystem = dataGridViewRooms.SelectedRows[0].Cells["FireExtinguishingSystem"]?.Value?.ToString() ?? string.Empty,
                    FirstAidKit = dataGridViewRooms.SelectedRows[0].Cells["FirstAidKit"]?.Value?.ToString() ?? string.Empty,

                    ImageString = dataGridViewRooms.SelectedRows[0].Cells["ImageString"]?.Value?.ToString() ?? string.Empty,
                };

                var response = await _client.PutAsJsonAsync("api/Room/UpdateRoom", newRoom);

                if (response.IsSuccessStatusCode)
                {
                    HistoryBindingModel his = new HistoryBindingModel()
                    {
                        StartDate = date,
                        Comment = $"Изменение записи об аудитории: {bN}-{num}, выведена из эксплуатацию",
                        RoomId = Id
                    };
                    await _client.PostAsJsonAsync("api/History/CreateHistory", his);
                }

                _logger.LogInformation("Аудитория {RoomNumber}-{BuildingNumber} (ID: {RoomId}) выведена из эксплуатации", num, bN, Id);

                CreateDoc(Id, num, bN, 2, date);
                LoadData();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при выводе аудитории из эксплуатации");
                MessageBox.Show("Ошибка при обновлении статуса аудитории", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddTec_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 1)
            {
                int roomId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
                int roomNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
                int buildNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingNumber"].Value);

                _logger.LogInformation("Открытие формы добавления техники в аудиторию {RoomNumber} (ID: {RoomId})", roomNumber, roomId);

                var service = Program.ServiceProvider?.GetService(typeof(FormRoomTechnics));
                if (service is FormRoomTechnics form)
                {
                    form.roomNumber = roomNumber;
                    form.roomId = roomId;
                    form.buildNumber = buildNumber;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _logger.LogInformation("Техника успешно добавлена в аудиторию");
                        LoadData();
                    }
                }
            }
            else
            {
                _logger.LogWarning("Попытка добавления техники без выбранной аудитории");
            }
        }

        private void buttonHistory_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 1)
            {
                int roomId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
                int roomNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
                int buildNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingNumber"].Value);

                _logger.LogInformation("Открытие истории аудитории {RoomNumber} (ID: {RoomId})", roomNumber, roomId);

                var service = Program.ServiceProvider?.GetService(typeof(FormHistory));
                if (service is FormHistory form)
                {
                    form.roomNumber = roomNumber;
                    form.roomId = roomId;
                    form.buildNumber = buildNumber;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
            else
            {
                _logger.LogWarning("Попытка просмотра истории без выбранной аудитории");
            }
        }

        private async void buttonRepair_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count != 1) return;

            int Id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
            int num = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
            int bId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingId"].Value);
            int bN = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingNumber"].Value);

            if (dataGridViewRooms.SelectedRows[0].Cells["availableString"].FormattedValue.ToString() == "Выведено из эксплуатации")
            {
                try
                {
                    var hist = await _client.GetFromJsonAsync<List<HistoryViewModel>>($"api/History/GetList?roomId={Id}");
                    hist.Reverse();
                    bool canRepair = true;
                    foreach (var h in hist)
                    {
                        if (h.Comment.Contains("введена в эксплуатацию"))
                        {
                            canRepair = true;
                            break;
                        }
                        if (h.EndDate.HasValue)
                        {
                            canRepair = false;
                            break;
                        }
                    }
                    if (!canRepair)
                    {
                        _logger.LogWarning("Попытка начала ремонта уже ремонтируемой аудитории {RoomNumber}-{BuildingNumber}", num, bN);
                        MessageBox.Show("Аудитория уже в ремонте", "", MessageBoxButtons.OK);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при проверке истории аудитории");
                    MessageBox.Show("Ошибка при проверке истории аудитории", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            try
            {
                RoomBindingModel newRoom = new RoomBindingModel()
                {
                    Id = Id,
                    Number = num,
                    Available = false,
                    BuildingId = bId,

                    Purpose = dataGridViewRooms.SelectedRows[0].Cells["Purpose"]?.Value?.ToString() ?? string.Empty,
                    Category = dataGridViewRooms.SelectedRows[0].Cells["Category"]?.Value?.ToString() ?? string.Empty,

                    TotalArea = dataGridViewRooms.SelectedRows[0].Cells["TotalArea"]?.Value is double totalArea ? totalArea : 0.0,
                    EquipmentArea = dataGridViewRooms.SelectedRows[0].Cells["EquipmentArea"]?.Value is double equipmentArea ? equipmentArea : 0.0,
                    NumberOfWorkstations = dataGridViewRooms.SelectedRows[0].Cells["NumberOfWorkstations"]?.Value is int numberOfWorkstations ? numberOfWorkstations : 0,
                    MaximumLoad = dataGridViewRooms.SelectedRows[0].Cells["MaximumLoad"]?.Value is double maximumLoad ? maximumLoad : 0.0,

                    LightingType = dataGridViewRooms.SelectedRows[0].Cells["VentilationSystem"]?.Value?.ToString() ?? string.Empty,

                    Illuminance = dataGridViewRooms.SelectedRows[0].Cells["Illuminance"]?.Value is double illuminance ? illuminance : 0.0,

                    VentilationSystem = dataGridViewRooms.SelectedRows[0].Cells["VentilationSystem"]?.Value?.ToString() ?? string.Empty,
                    HeatingSystem = dataGridViewRooms.SelectedRows[0].Cells["HeatingSystem"]?.Value?.ToString() ?? string.Empty,
                    TemperatureAndHumidity = dataGridViewRooms.SelectedRows[0].Cells["TemperatureAndHumidity"]?.Value?.ToString() ?? string.Empty,
                    WaterSupplySystem = dataGridViewRooms.SelectedRows[0].Cells["WaterSupplySystem"]?.Value?.ToString() ?? string.Empty,
                    SewageSystem = dataGridViewRooms.SelectedRows[0].Cells["SewageSystem"]?.Value?.ToString() ?? string.Empty,
                    CentralizedPipelines = dataGridViewRooms.SelectedRows[0].Cells["CentralizedPipelines"]?.Value?.ToString() ?? string.Empty,
                    ElectricalProtectionSystem = dataGridViewRooms.SelectedRows[0].Cells["ElectricalProtectionSystem"]?.Value?.ToString() ?? string.Empty,
                    AlarmSystem = dataGridViewRooms.SelectedRows[0].Cells["AlarmSystem"]?.Value?.ToString() ?? string.Empty,
                    ProtectiveEquipment = dataGridViewRooms.SelectedRows[0].Cells["ProtectiveEquipment"]?.Value?.ToString() ?? string.Empty,
                    FireExtinguishingSystem = dataGridViewRooms.SelectedRows[0].Cells["FireExtinguishingSystem"]?.Value?.ToString() ?? string.Empty,
                    FirstAidKit = dataGridViewRooms.SelectedRows[0].Cells["FirstAidKit"]?.Value?.ToString() ?? string.Empty,

                    ImageString = dataGridViewRooms.SelectedRows[0].Cells["ImageString"]?.Value?.ToString() ?? string.Empty,
                };

                _logger.LogInformation("Открытие формы ремонта аудитории {RoomNumber}-{BuildingNumber}", num, bN);

                var service = Program.ServiceProvider?.GetService(typeof(FormRepair));
                DateTime? dataS = null;
                DateTime? dataE = null;
                if (service is FormRepair form)
                {
                    form.roomId = Id;
                    form.roomNumber = num;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        await _client.PutAsJsonAsync("api/Room/UpdateRoom", newRoom);
                        dataS = form.dS;
                        dataE = form.dE;
                        _logger.LogInformation("Ремонт аудитории {RoomNumber}-{BuildingNumber} (ID: {RoomId}) начат", num, bN, Id);
                        LoadData();
                    }
                }

                CreateDoc(Id, num, bN, 3, dataS.Value ,dataE);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при начале ремонта аудитории");
                MessageBox.Show("Ошибка при начале ремонта", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void CreateDoc(int Id, int num, int bId, int type, DateTime date, DateTime? dateEnd = null)
        {

            try
            {
                _logger.LogInformation("Создание документа для аудитории {RoomNumber}-{BuildingNumber} (Тип: {DocType})", num, bId, type);

                string selectedFontStyle = "none";
                string selectedFontSize = "none";
                var service1 = Program.ServiceProvider?.GetService(typeof(FormPrintSettings));
                if (service1 is FormPrintSettings form1)
                {
                    if (form1.ShowDialog() == DialogResult.OK)
                    {
                        selectedFontStyle = form1.SelectedFontStyle;
                        selectedFontSize = form1.SelectedFontSize;
                        LoadData();
                    }
                }

                List<string> positions = new();
                List<string> names = new();

                var service = Program.ServiceProvider?.GetService(typeof(FormSigns));
                if (service is FormSigns form)
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        positions = form.Positions;
                        names = form.Names;
                    }
                }

                RoomReport rep = new RoomReport()
                {
                    RoomId = Id,
                    RoomNumber = num,
                    BuildingNumber = bId,
                    date = date,
                    Type = type,
                    dateEnd = dateEnd,
                    FontStyle = selectedFontStyle,
                    FontSize = selectedFontSize,
                };

                for (int i = 0; i < positions.Count; i++)
                {
                    rep.signs.Add(new SignatureDto(positions[i], names[i]));
                }

                var response = await _client.PostAsJsonAsync("api/Report/CreateDocAV", rep);

                if (response.IsSuccessStatusCode)
                {
                    var bytes = await response.Content.ReadAsByteArrayAsync();

                    SaveFileDialog saveDialog = new SaveFileDialog();
                    saveDialog.Filter = "PDF Files|*.pdf";
                    saveDialog.DefaultExt = ".pdf";
                    saveDialog.AddExtension = true;
                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = saveDialog.FileName;
                        File.WriteAllBytes(saveDialog.FileName, bytes);
                        _logger.LogInformation("Документ успешно сохранен: {FilePath}", filePath);
                        MessageBox.Show("Файл успешно сохранен!");
                        Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                    }
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Ошибка при создании документа: {Error}", error);
                    MessageBox.Show($"Ошибка: {error}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании документа");
                MessageBox.Show("Ошибка при создании документа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCard_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 1)
            {
                int roomId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
                int roomNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
                int buildNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingNumber"].Value);

                _logger.LogInformation("Открытие карточки аудитории {RoomNumber}-{BuildingNumber}", roomNumber, buildNumber);

                var service = Program.ServiceProvider?.GetService(typeof(FormCard));
                if (service is FormCard form)
                {
                    form.roomNumber = roomNumber;
                    form.roomId = roomId;
                    form.buildNumber = buildNumber;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
            else
            {
                _logger.LogWarning("Попытка открытия карточки без выбранной аудитории");
            }
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Сброс поиска");
            LoadData();
        }

        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Сброс фильтра");
            for (int i = 0; i < checkedListBoxBuilds.Items.Count; i++)
            {
                checkedListBoxBuilds.SetItemChecked(i, false);
            }
            for (int i = 0; i < checkedListBoxAva.Items.Count; i++)
            {
                checkedListBoxAva.SetItemChecked(i, false);
            }
            LoadData();
        }
    }
}