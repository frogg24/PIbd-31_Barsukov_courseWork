using Contracts.ViewModels;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormHistory : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormHistory> _logger;
        private int _roomId;
        private int _roomNumber;
        private int _buildNumber;

        public int roomId { set { _roomId = value; } }
        public int roomNumber { set { _roomNumber = value; } }
        public int buildNumber { set { _buildNumber = value; } }

        public FormHistory(ILogger<FormHistory> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма истории аудитории инициализирована");
        }

        private void FormHistory_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Загрузка истории для аудитории {BuildingNumber}-{RoomNumber} (ID: {RoomId})", _buildNumber, _roomNumber, _roomId);
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogInformation("Загрузка данных истории...");
                var his = await _client.GetFromJsonAsync<List<HistoryViewModel>>($"api/History/GetList?roomid={_roomId}");

                if (his != null)
                {
                    labelNumber.Text = $"История аудитории {_buildNumber}-{_roomNumber}";

                    dataGridViewHistory.DataSource = his;
                    dataGridViewHistory.Columns["Comment"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewHistory.Columns["id"].Visible = false;
                    dataGridViewHistory.Columns["roomid"].Visible = false;
                    dataGridViewHistory.Columns["StartDate"].Visible = false;
                    dataGridViewHistory.Columns["EndDate"].Visible = false;

                    // Добавляем колонку для отображения диапазона дат
                    dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "DateRange",
                        HeaderText = "Дата",
                        DataPropertyName = "DateRange",
                        AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    });

                    dataGridViewHistory.DataSource = his;

                    // Форматирование ячейки с датами
                    dataGridViewHistory.CellFormatting += (s, e) =>
                    {
                        if (e.ColumnIndex == dataGridViewHistory.Columns["DateRange"].Index && e.RowIndex >= 0)
                        {
                            var row = dataGridViewHistory.Rows[e.RowIndex];
                            var start = ((HistoryViewModel)row.DataBoundItem).StartDate;
                            var end = ((HistoryViewModel)row.DataBoundItem).EndDate;

                            if (end.HasValue)
                            {
                                e.Value = $"{start:dd.MM.yyyy} — {end:dd.MM.yyyy}";
                            }
                            else
                            {
                                e.Value = $"{start:dd.MM.yyyy}";
                            }

                            e.FormattingApplied = true;
                        }
                    };

                    dataGridViewHistory.Columns["Comment"].FillWeight = 75;
                    dataGridViewHistory.Columns["DateRange"].FillWeight = 25;
                    dataGridViewHistory.ClearSelection();

                    _logger.LogInformation("Успешно загружено {HistoryCount} записей истории", his.Count);
                }
                else
                {
                    _logger.LogWarning("История для аудитории не найдена");
                    MessageBox.Show("Не удалось загрузить историю аудитории", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке истории аудитории {BuildingNumber}-{RoomNumber}", _buildNumber, _roomNumber);
                MessageBox.Show("Произошла ошибка при загрузке истории", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}