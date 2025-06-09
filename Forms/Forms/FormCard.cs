using Contracts.Other;
using Contracts.ViewModels;
using Database.Models;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormCard : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormCard> _logger;
        private int _roomId;
        private int _roomNumber;
        private int _buildNumber;
        private List<RoomTechnicViewModel> _technic;
        private List<HistoryViewModel> _histories;

        public int roomId { set { _roomId = value; } }
        public int roomNumber { set { _roomNumber = value; } }
        public int buildNumber { set { _buildNumber = value; } }

        public FormCard(ILogger<FormCard> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма карточки аудитории инициализирована");
        }

        private async void LoadData()
        {
            try
            {
                labelName.Text = $"Аудитория {_buildNumber}-{_roomNumber}";
                _logger.LogInformation("Загрузка данных для аудитории {BuildingNumber}-{RoomNumber} (ID: {RoomId})",
                    _buildNumber, _roomNumber, _roomId);

                // Загрузка техники в аудитории
                var roomTecs = await _client.GetFromJsonAsync<List<RoomTechnicViewModel>>($"api/Room/GetRoomTechnic?roomid={_roomId}");
                if (roomTecs != null)
                {
                    _technic = roomTecs;
                    dataGridViewTec.DataSource = roomTecs;
                    dataGridViewTec.Columns["technicid"].Visible = false;
                    dataGridViewTec.Columns["roomid"].Visible = false;
                    dataGridViewTec.Columns["id"].Visible = false;


                    dataGridViewTec.Columns["quantity"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewTec.Columns["technicname"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewTec.Columns["Descriprion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewTec.Columns["roomnumber"].Visible = false;

                    dataGridViewTec.Columns["technicname"].FillWeight = 30;
                    dataGridViewTec.Columns["quantity"].FillWeight = 10;
                    dataGridViewTec.Columns["Descriprion"].FillWeight = 60;

                    dataGridViewTec.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dataGridViewTec.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    dataGridViewTec.ClearSelection();
                    _logger.LogInformation("Загружено {TechnicCount} единиц техники для аудитории", roomTecs.Count);
                }
                else
                {
                    _logger.LogWarning("Не удалось загрузить данные о технике для аудитории");
                }

                // Загрузка истории аудитории
                var his = await _client.GetFromJsonAsync<List<HistoryViewModel>>($"api/History/GetList?roomid={_roomId}");
                if (his != null)
                {
                    _histories = his;
                    dataGridViewHistory.DataSource = his;

                    dataGridViewHistory.Columns["Comment"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewHistory.Columns["id"].Visible = false;
                    dataGridViewHistory.Columns["roomid"].Visible = false;
                    dataGridViewHistory.Columns["StartDate"].Visible = false;
                    dataGridViewHistory.Columns["EndDate"].Visible = false;


                    dataGridViewHistory.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        Name = "DateRange",
                        HeaderText = "Дата",
                        DataPropertyName = "DateRange",
                        AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                    });

                    dataGridViewHistory.DataSource = his;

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
                    _logger.LogInformation("Загружено {HistoryCount} записей истории для аудитории", his.Count);
                }
                else
                {
                    _logger.LogWarning("Не удалось загрузить историю для аудитории");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке данных для аудитории {BuildingNumber}-{RoomNumber}", _buildNumber, _roomNumber);
                MessageBox.Show("Произошла ошибка при загрузке данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormCard_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы карточки аудитории {BuildingNumber}-{RoomNumber}", _buildNumber, _roomNumber);
            LoadData();
        }

        private async void buttonPrint_Click(object sender, EventArgs e)
        {
            try
            {
                _logger.LogInformation("Начало процесса генерации отчета для аудитории {BuildingNumber}-{RoomNumber}", _buildNumber, _roomNumber);

                string selectedFontStyle = "none";
                string selectedFontSize = "none";
                var service1 = Program.ServiceProvider?.GetService(typeof(FormPrintSettings));
                if (service1 is FormPrintSettings form1)
                {
                    if (form1.ShowDialog() == DialogResult.OK)
                    {
                        selectedFontStyle = form1.SelectedFontStyle;
                        selectedFontSize = form1.SelectedFontSize;
                    }
                }

                var rep = new RoomCard()
                {
                    RoomId = _roomId,
                    RoomNumber = _roomNumber,
                    BuildingNumber = _buildNumber,
                    RoomTechnics = _technic ?? new List<RoomTechnicViewModel>(),
                    Histories = _histories,
                    FontStyle = selectedFontStyle,
                    FontSize = selectedFontSize,
                };

                _logger.LogInformation("Отправка запроса на генерацию отчета (Техника: {TechnicCount}, История: {HistoryCount})", rep.RoomTechnics?.Count ?? 0, rep.Histories?.Count ?? 0);

                var response = await _client.PostAsJsonAsync("api/Report/CreateRoomCard", rep);

                if (response.IsSuccessStatusCode)
                {
                    var bytes = await response.Content.ReadAsByteArrayAsync();
                    _logger.LogInformation("Отчет успешно сгенерирован, размер файла: {FileSize} байт", bytes.Length);

                    using (SaveFileDialog saveDialog = new SaveFileDialog())
                    {
                        saveDialog.Filter = "PDF Files|*.pdf";
                        saveDialog.DefaultExt = ".pdf";
                        saveDialog.AddExtension = true;

                        if (saveDialog.ShowDialog() == DialogResult.OK)
                        {
                            string filePath = saveDialog.FileName;
                            File.WriteAllBytes(filePath, bytes);
                            _logger.LogInformation("Отчет сохранен по пути: {FilePath}", filePath);

                            MessageBox.Show("Файл успешно сохранен!");
                            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                        }
                        else
                        {
                            _logger.LogInformation("Сохранение отчета отменено пользователем");
                        }
                    }

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Ошибка генерации отчета: {Error}", error);
                    MessageBox.Show($"Ошибка: {error}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при генерации отчета для аудитории {BuildingNumber}-{RoomNumber}", _buildNumber, _roomNumber);
                MessageBox.Show("Произошла ошибка при генерации отчета", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}