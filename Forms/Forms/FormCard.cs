using Contracts.Other;
using Contracts.ViewModels;
using DesctopSheduleManager.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
        int _roomId;
        int _roomNumber;
        int _buildNumber;
        List<RoomTechnicViewModel> _technic;
        List<HistoryViewModel> _histories;
        public int roomId { set { _roomId = value; } }
        public int roomNumber { set { _roomNumber = value; } }
        public int buildNumber { set { _buildNumber = value; } }
        public FormCard()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private async void LoadData()
        {
            labelName.Text = $"Аудитория {_buildNumber}-{_roomNumber}";

            var roomTecs = await _client.GetFromJsonAsync<List<RoomTechnicViewModel>>($"api/Room/GetRoomTechnic?roomid={_roomId}");
            if (roomTecs != null)
            {
                _technic = roomTecs;
                dataGridViewTec.DataSource = roomTecs;
                dataGridViewTec.Columns["technicid"].Visible = false;
                dataGridViewTec.Columns["roomid"].Visible = false;
                dataGridViewTec.Columns["quantity"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dataGridViewTec.Columns["technicname"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dataGridViewTec.Columns["roomnumber"].Visible = false;
                dataGridViewTec.ClearSelection();
            }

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
            }
        }

        private void FormCard_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private async void buttonPrint_Click(object sender, EventArgs e)
        {
            //var service = Program.ServiceProvider?.GetService(typeof(FormSigns));
            //if (service is FormSigns form)
            //{
            //    if (form.ShowDialog() == DialogResult.OK)
            //    {
            //        positions = form.Positions;
            //        names = form.Names;
            //    }
            //}

            RoomCard rep = new RoomCard()
            {
                RoomId = _roomId,
                RoomNumber = _roomNumber,
                BuildingNumber = _buildNumber,
                RoomTechnics = _technic,
            };
            if (_histories.Count >= 10)
            {
                rep.Histories = _histories.GetRange(_histories.Count -11, 10);
            }
            else
            {
                rep.Histories = _histories;
            }

            //for (int i = 0; i < positions.Count; i++)
            //{
            //    rep.signs.Add(new SignatureDto(positions[i], names[i]));
            //}

            var response = await _client.PostAsJsonAsync("api/Report/CreateRoomCard", rep);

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
                    MessageBox.Show("Файл успешно сохранен!");
                    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                }
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Ошибка: {error}");
            }
        }
    }
}
