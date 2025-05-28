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
    public partial class FormTechnic : Form
    {
        private readonly HttpClient _client;
        private int? _id;
        public int Id { set { _id = value; } }
        public FormTechnic()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private async void FormTechnic_Load(object sender, EventArgs e)
        {
            if (_id.HasValue)
            {
                try
                {
                    var technics = await _client.GetFromJsonAsync<List<TechnicViewModel>>($"api/Technic/GetList?id={_id}");
                    if (technics != null && technics.Count == 1)
                    {
                        textName.Text = technics[0].Name.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            string name;
            if (string.IsNullOrWhiteSpace(textName.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            try
            {
                name = textName.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то не так, нормально вводить надо");
                return;
            }

            TechnicBindingModel newTechnic = new TechnicBindingModel()
            {
                Name = name
            };

            if (_id.HasValue)
            {
                newTechnic.Id = _id.Value;
                await _client.PutAsJsonAsync("api/Technic/UpdateTechnic", newTechnic);
            }
            else
            {
                await _client.PostAsJsonAsync("api/Technic/CreateTechnic", newTechnic);
            }
            MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
