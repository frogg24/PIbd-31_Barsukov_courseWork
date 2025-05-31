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
    public partial class FormRoomTechnic : Form
    {
        private readonly HttpClient _client;
        private int? _id;
        private int? _roomId;
        
        public int Id { set { _id = value; } }
        public int roomId { set { _roomId = value; } }
        public FormRoomTechnic()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private async void FormRoomTechnic_Load(object sender, EventArgs e)
        {
            var technics = await _client.GetFromJsonAsync<List<TechnicBindingModel>>($"api/Technic/GetList");
            comboBoxTecs.Items.Clear();
            foreach (TechnicBindingModel build in technics)
            {
                comboBoxTecs.Items.Add(build.Name.ToString());
            }
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            //комната у меня есть, технику я выбираю,получаю по ним сущность либо нул и либо создаю либо 
            int quantity;
            int tecId;

            if (numericUpDownQ.Value <=0 || comboBoxTecs.SelectedIndex == -1)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            try
            {
                quantity = Convert.ToInt32(numericUpDownQ.Value);
                //TODO: возможно в зашрузке формы сохранять лит чтобы не делать этот запрос
                var t = await _client.GetFromJsonAsync<List<TechnicViewModel>>($"api/Technic/GetList?name={comboBoxTecs.SelectedItem?.ToString()}");
                tecId = t[0].Id;

                var roomTec = await _client.GetFromJsonAsync<List<RoomTechnicViewModel>>($"api/Room/GetRoomTechnic?roomId={_roomId}&technicId={tecId}");

                RoomTechnicBindingModel model = new RoomTechnicBindingModel()
                {
                    RoomId = _roomId.Value,
                    TechnicId = tecId,
                };

                if (roomTec.Count == 0)
                {
                    model.Quantity = Convert.ToInt32(numericUpDownQ.Value);
                    await _client.PostAsJsonAsync("api/Room/AddRoomTechnic", model);
                }
                else
                {
                    model.Quantity = roomTec[0].Quantity + Convert.ToInt32(numericUpDownQ.Value);
                    model.Id = _id.Value;
                    await _client.PutAsJsonAsync("api/Room/UpdateRoomTechnics", model);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то не так, нормально вводить надо");
                return;
            }

            MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
