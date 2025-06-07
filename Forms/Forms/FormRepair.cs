using Contracts.BindingModels;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormRepair : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormRepair> _logger;
        private int _roomId;
        private int _roomNumber;
        public DateTime dS { get; set; }
        public DateTime dE { get; set; }

        public int roomId { set { _roomId = value; } }
        public int roomNumber { set { _roomNumber = value; } }

        public FormRepair(ILogger<FormRepair> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма ремонта аудитории инициализирована");
        }

        private async void buttonRepair_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime startDate = monthCalendarStart.SelectionStart;
                DateTime endDate = monthCalendarEnd.SelectionStart;

                dS = startDate;
                dE = endDate;

                _logger.LogInformation("Начало создания записи о ремонте. Аудитория: {RoomNumber} (ID: {RoomId}), Период: {StartDate} - {EndDate}", _roomNumber, _roomId, startDate.ToShortDateString(), endDate.ToShortDateString());

                HistoryBindingModel his = new HistoryBindingModel()
                {
                    RoomId = _roomId,
                    StartDate = startDate,
                    EndDate = endDate,
                    Comment = $"Ремонт в аудитории {_roomNumber}; Аудитория выведена из эксплуатации"
                };

                var response = await _client.PostAsJsonAsync("api/History/CreateHistory", his);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Запись о ремонте успешно создана");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Ошибка при создании записи о ремонте: {Error}", error);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании записи о ремонте");
                MessageBox.Show("Произошла ошибка при создании записи о ремонте", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}