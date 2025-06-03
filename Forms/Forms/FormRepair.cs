using Contracts.BindingModels;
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
    public partial class FormRepair : Form
    {
        private readonly HttpClient _client;
        int _roomId;
        int _roomNumber;
        public int roomId { set { _roomId = value; } }
        public int roomNumber { set { _roomNumber = value; } }
        public DateTime d { get; set; }
        public FormRepair()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private async void buttonRepair_Click(object sender, EventArgs e)
        {
            d = monthCalendarEnd.SelectionStart;
            HistoryBindingModel his = new HistoryBindingModel()
            {
                RoomId = _roomId,
                StartDate = monthCalendarStart.SelectionStart,
                EndDate = monthCalendarEnd.SelectionStart,
                Comment = $"Ремонт в аудитории {_roomNumber}"
            };
            await _client.PostAsJsonAsync("api/History/CreateHistory", his);


            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
