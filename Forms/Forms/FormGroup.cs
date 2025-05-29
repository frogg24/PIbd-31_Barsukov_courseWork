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
    public partial class FormGroup : Form
    {
        private readonly HttpClient _client;
        private int? _id;
        public int Id { set { _id = value; } }
        public FormGroup()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private async void FormGroup_Load(object sender, EventArgs e)
        {
            var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>($"api/Department/GetList");
            comboBoxDep.Items.Clear();
            foreach (DepartmentViewModel dep in deps)
            {
                comboBoxDep.Items.Add(dep.Name.ToString());
            }

            if (_id.HasValue)
            {
                try
                {
                    var groups = await _client.GetFromJsonAsync<List<GroupViewModel>>($"api/Group/GetList?id={_id}");
                    if (groups != null && groups.Count == 1)
                    {
                        textName.Text = groups[0].Name.ToString();
                    }

                    //int index = deps.FindIndex(d => d.Id == groups[0].DepartmentId);
                    //if (index != -1)
                    //{
                    //    comboBoxDep.SelectedIndex = index;
                    //}
                    //var targetDep = deps.FirstOrDefault(d => d.Id == groups[0].DepartmentId);

                    //if (targetDep != null)
                    //{
                    //    // Устанавливаем через значение, а не индекс
                    //    comboBoxDep.SelectedItem = targetDep.Name;
                    //}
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
            int depId;

            if (string.IsNullOrWhiteSpace(textName.Text) && comboBoxDep.SelectedIndex == -1)
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            try
            {
                name = textName.Text;
                var g = await _client.GetFromJsonAsync<List<GroupViewModel>>($"api/Department/GetList?name={comboBoxDep.SelectedItem?.ToString()}");
                depId = g[0].Id;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то не так, нормально вводить надо");
                return;
            }

            GroupBindingModel newGroup = new GroupBindingModel()
            {
                Name = name,
                DepartmentId = depId
            };

            if (_id.HasValue)
            {
                newGroup.Id = _id.Value;
                await _client.PutAsJsonAsync("api/Group/UpdateGroup", newGroup);
            }
            else
            {
                await _client.PostAsJsonAsync("api/Group/CreateGroup", newGroup);
            }
            MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
