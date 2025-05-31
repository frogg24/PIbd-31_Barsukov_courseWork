using Contracts.ViewModels;
using Database.Models;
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
    public partial class FormRoomTechnics : Form
    {
        private readonly HttpClient _client;
        int _roomId;
        int _roomNumber;
        int _buildNumber;
        public int roomId { set { _roomId = value; } }
        public int roomNumber { set { _roomNumber = value; } }
        public int buildNumber { set { _buildNumber = value; } }
        public FormRoomTechnics()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }
        private async void LoadData()
        {
            var roomTecs = await _client.GetFromJsonAsync<List<RoomTechnicViewModel>>($"api/Room/GetRoomTechnic?roomid={_roomId}");
            if (roomTecs != null)
            {
                dataGridViewRooms.DataSource = roomTecs;

                labelRoomNumber.Text = $"Аудитория {_buildNumber}-{_roomNumber}";

                dataGridViewRooms.Columns["technicid"].Visible = false;
                dataGridViewRooms.Columns["roomid"].Visible = false;
                dataGridViewRooms.Columns["quantity"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dataGridViewRooms.Columns["technicname"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dataGridViewRooms.Columns["roomnumber"].Visible = false;

                dataGridViewRooms.ClearSelection();
            }
        }
        private void FormRoomTechnics_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormRoomTechnic));
            if (service is FormRoomTechnic form)
            {
                form.roomId = _roomId;
                form.remove = false;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            //TODO: Каскадное удаление
            //if (dataGridViewRooms.SelectedRows.Count == 1)
            //{
            //    if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //    {
            //        int id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);

            //        try
            //        {
            //            var technics = await _client.DeleteAsync($"api/Room/DeleteRoomTechnics/{id}");
            //            LoadData();
            //        }
            //        catch (Exception ex)
            //        {
            //            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }
            //    }
            //}

            var service = Program.ServiceProvider?.GetService(typeof(FormRoomTechnic));
            if (service is FormRoomTechnic form)
            {
                form.roomId = _roomId;
                form.remove = true;
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }
    }
}
