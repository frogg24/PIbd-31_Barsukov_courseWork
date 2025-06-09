using Contracts.ViewModels;
using Database.Models;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormRoomTechnics : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormRoomTechnics> _logger;
        private int _roomId;
        private int _roomNumber;
        private int _buildNumber;

        public int roomId { set { _roomId = value; } }
        public int roomNumber { set { _roomNumber = value; } }
        public int buildNumber { set { _buildNumber = value; } }

        public FormRoomTechnics(ILogger<FormRoomTechnics> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма списка техники в аудитории инициализирована");
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogInformation("Загрузка техники для аудитории {BuildingNumber}-{RoomNumber} (ID: {RoomId})",
                    _buildNumber, _roomNumber, _roomId);

                var roomTecs = await _client.GetFromJsonAsync<List<RoomTechnicViewModel>>(
                    $"api/Room/GetRoomTechnic?roomid={_roomId}");

                if (roomTecs != null)
                {
                    dataGridView.DataSource = roomTecs;
                    labelRoomNumber.Text = $"Техника в аудитории {_buildNumber}-{_roomNumber}";

                    dataGridView.Columns["technicid"].Visible = false;
                    dataGridView.Columns["roomid"].Visible = false;
                    dataGridView.Columns["id"].Visible = false;
                    dataGridView.Columns["quantity"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridView.Columns["technicname"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridView.Columns["Descriprion"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridView.Columns["roomnumber"].Visible = false;

                    dataGridView.Columns["technicname"].FillWeight = 30;
                    dataGridView.Columns["quantity"].FillWeight = 10;
                    dataGridView.Columns["Descriprion"].FillWeight = 60;

                    dataGridView.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dataGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    dataGridView.ClearSelection();

                    _logger.LogInformation("Загружено {TechnicCount} единиц техники", roomTecs.Count);
                }
                else
                {
                    _logger.LogWarning("Техника для аудитории не найдена");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке техники аудитории");
                MessageBox.Show("Ошибка загрузки данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormRoomTechnics_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Загрузка формы списка техники");
            LoadData();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы добавления техники");
            var service = Program.ServiceProvider?.GetService(typeof(FormRoomTechnic));
            if (service is FormRoomTechnic form)
            {
                form.roomId = _roomId;
                form.remove = false;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _logger.LogInformation("Техника успешно добавлена");
                    LoadData();
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы удаления техники");
            var service = Program.ServiceProvider?.GetService(typeof(FormRoomTechnic));
            if (service is FormRoomTechnic form)
            {
                form.roomId = _roomId;
                form.remove = true;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _logger.LogInformation("Техника успешно удалена");
                    LoadData();
                }
            }
        }
    }
}