using BusinessLogic;
using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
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
    public partial class FormGroups : Form
    {
        private readonly HttpClient _client;
        private int _sortTypeGroup;
        private int _sortTypeDep;
        public FormGroups()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _sortTypeGroup = 0;
            _sortTypeDep = 0;
        }

        private void FormGroups_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                var technics = await _client.GetFromJsonAsync<List<GroupViewModel>>("api/Group/GetList");
                var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>("api/Department/GetList");

                if (technics != null && deps != null)
                {
                    dataGridViewGroups.DataSource = technics;
                    dataGridViewGroups.Columns["name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewGroups.Columns["departmentid"].Visible = false;
                    dataGridViewGroups.Columns["departmentname"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                    checkedListBoxDeps.Items.Clear();
                    foreach (var dep in deps)
                    {
                        checkedListBoxDeps.Items.Add(dep.Name);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormGroup));
            if (service is FormGroup form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    _sortTypeGroup = 0;
                    _sortTypeDep = 0;
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewGroups.SelectedRows.Count == 1)
            {
                var service = Program.ServiceProvider?.GetService(typeof(FormGroup));
                if (service is FormGroup form)
                {
                    form.Id = Convert.ToInt32(dataGridViewGroups.SelectedRows[0].Cells["Id"].Value);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                        _sortTypeGroup = 0;
                        _sortTypeDep = 0;
                    }
                }
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            //TODO: Каскадное удаление
            if (dataGridViewGroups.SelectedRows.Count == 1)
            {
                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridViewGroups.SelectedRows[0].Cells["Id"].Value);

                    try
                    {
                        var technics = await _client.DeleteAsync($"api/Group/DeleteGroup/{id}");
                        LoadData();
                        _sortTypeGroup = 0;
                        _sortTypeDep = 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                LoadData();
                return;
            }
            string req = string.Empty;
            try
            {
                if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
                {
                    req = textBoxSearch.Text;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то не то", "Ошибка", MessageBoxButtons.OK);
                return;
            }
            var groups = await _client.GetFromJsonAsync<List<GroupViewModel>>($"api/Group/GetList?name={req}");
            dataGridViewGroups.DataSource = groups;
        }

        private async void buttonFilter_Click(object sender, EventArgs e)
        {
            var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>($"api/Department/GetList");
            var groups = await _client.GetFromJsonAsync<List<GroupViewModel>>("api/Group/GetList");

            List<string> list = new List<string>();

            foreach (var dep in checkedListBoxDeps.CheckedItems)
            {
                list.Add(dep.ToString());
            }

            if (list.Count ==  0)
            {
                foreach (var dep in checkedListBoxDeps.Items)
                {
                    list.Add(dep.ToString());
                }
            }

            var filteredDeps = deps.Where(d => list.Contains(d.Name)).ToList();
            var filteredDepIds = filteredDeps.Select(d => d.Id).ToList();

            var filteredGroups = groups?.Where(g => filteredDepIds.Contains(g.DepartmentId)).ToList() ?? new List<GroupViewModel>();
            dataGridViewGroups.DataSource = filteredGroups;
        }
    }
}
