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
        private bool _remove;
        
        public int Id { set { _id = value; } }
        public int roomId { set { _roomId = value; } }
        public bool remove { set { _remove = value; } }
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


                HistoryBindingModel history = new HistoryBindingModel()
                {
                    RoomId = _roomId.Value,
                    StartDate = DateTime.Now,
                };


                if (roomTec.Count == 0 && !_remove)
                {
                    model.Quantity = Convert.ToInt32(numericUpDownQ.Value);
                    await _client.PostAsJsonAsync("api/Room/AddRoomTechnic", model);

                    history.Comment = $"Добавлена новая техника: {comboBoxTecs.SelectedItem?.ToString()}; количество: {Convert.ToInt32(numericUpDownQ.Value)}";
                    await _client.PostAsJsonAsync("api/History/CreateHistory", history);
                }
                else if (roomTec.Count == 0 && _remove)
                {
                    MessageBox.Show("Такой техникик в этой аудитории нет!");
                }
                else if (!_remove)
                {
                    model.Quantity = roomTec[0].Quantity + Convert.ToInt32(numericUpDownQ.Value);
                    model.Id = roomTec[0].Id;
                    await _client.PutAsJsonAsync("api/Room/UpdateRoomTechnics", model);

                    history.Comment = $"Добавлена техника: {comboBoxTecs.SelectedItem?.ToString()}; количество: {Convert.ToInt32(numericUpDownQ.Value)}";
                    await _client.PostAsJsonAsync("api/History/CreateHistory", history);
                }
                else
                {
                    model.Quantity = roomTec[0].Quantity - Convert.ToInt32(numericUpDownQ.Value);
                    model.Id = roomTec[0].Id;
                    if (model.Quantity > 0)
                    {
                        await _client.PutAsJsonAsync("api/Room/UpdateRoomTechnics", model);
                        history.Comment = $"Убрана техника: {comboBoxTecs.SelectedItem?.ToString()}; количество: {Convert.ToInt32(numericUpDownQ.Value)}";
                    }
                    else
                    {
                        await _client.DeleteAsync($"api/Room/DeleteRoomTechnics/{roomTec[0].Id}");
                        history.Comment = $"Убрана все техника: {comboBoxTecs.SelectedItem?.ToString()}";
                    }

                    await _client.PostAsJsonAsync("api/History/CreateHistory", history);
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
