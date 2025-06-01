using Contracts.ViewModels;
using DesctopSheduleManager.Utilities;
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
        int _roomId;
        int _roomNumber;
        int _buildNumber;
        public int roomId { set { _roomId = value; } }
        public int roomNumber { set { _roomNumber = value; } }
        public int buildNumber { set { _buildNumber = value; } }
        public FormHistory()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private void FormHistory_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private async void LoadData()
        {
            var his = await _client.GetFromJsonAsync<List<HistoryViewModel>>($"api/History/GetList?roomid={_roomId}");
            if (his != null)
            {
                dataGridViewHistory.DataSource = his;

                labelNumber.Text = $"История аудитории {_buildNumber}-{_roomNumber}";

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
    }
}
