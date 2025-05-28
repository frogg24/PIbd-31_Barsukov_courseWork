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
    public partial class FormDepartment : Form
    {
        private readonly HttpClient _client;
        private int? _id;
        public int Id { set { _id = value; } }
        public FormDepartment()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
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

            DepartmentBindingModel newDepartment = new DepartmentBindingModel()
            {
                Name = name
            };

            if (_id.HasValue)
            {
                newDepartment.Id = _id.Value;
                await _client.PutAsJsonAsync("api/Department/UpdateDepartment", newDepartment);
            }
            else
            {
                await _client.PostAsJsonAsync("api/Department/CreateDepartment", newDepartment);
            }
            MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
            DialogResult = DialogResult.OK;
            Close();
        }

        private async void FormDepartment_Load(object sender, EventArgs e)
        {
            if (_id.HasValue)
            {
                try
                {
                    var departments = await _client.GetFromJsonAsync<List<DepartmentViewModel>>($"api/Department/GetList?id={_id}");
                    if (departments != null && departments.Count == 1)
                    {
                        textName.Text = departments[0].Name.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
