using Contracts.BindingModels;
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
    public partial class FormRoom : Form
    {
        private readonly HttpClient _client;
        private int? _id;
        public int Id { set { _id = value; } }
        public FormRoom()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            int name;
            int buildId;

            if (string.IsNullOrWhiteSpace(textName.Text) || comboBoxBuildings.SelectedIndex == -1)
            {
                MessageBox.Show("Заполните все поля корректно");
                return;
            }
            try
            {
                name = int.Parse(textName.Text);
                var g = await _client.GetFromJsonAsync<List<GroupViewModel>>($"api/Building/GetList?number={comboBoxBuildings.SelectedItem?.ToString()}");
                buildId = g[0].Id;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то не так, нормально вводить надо");
                return;
            }

            RoomBindingModel newRoom = new RoomBindingModel()
            {
                Number = name,
                BuildingId = buildId,
                Available = false,
            };

            if (_id.HasValue)
            {
                newRoom.Id = _id.Value;
                await _client.PutAsJsonAsync("api/Room/UpdateRoom", newRoom);
            }
            else
            {
                await _client.PostAsJsonAsync("api/Room/CreateRoom", newRoom);
            }
            MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
            DialogResult = DialogResult.OK;
            Close();
        }

        private async void FormRoom_Load(object sender, EventArgs e)
        {
            var buildings = await _client.GetFromJsonAsync<List<BuildingBindingModel>>($"api/Building/GetList");
            comboBoxBuildings.Items.Clear();
            foreach (BuildingBindingModel build in buildings)
            {
                comboBoxBuildings.Items.Add(build.Number.ToString());
            }

            if (_id.HasValue)
            {
                try
                {
                    var room = await _client.GetFromJsonAsync<List<RoomViewModel>>($"api/Room/GetList?id={_id}");
                    if (room != null && room.Count == 1)
                    {
                        textName.Text = room[0].Number.ToString();
                    }

                    string name = room[0].BuildingNumber.ToString();
                    comboBoxBuildings.SelectedItem = name;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
