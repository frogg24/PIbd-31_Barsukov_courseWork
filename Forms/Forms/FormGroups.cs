using BusinessLogic;
using Contracts.BusinesLogicContracts;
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
    public partial class FormGroups : Form
    {
        private IGroupLogic _groupLogic;
        private readonly HttpClient _client;
        private int _sortTypeGroup;
        private int _sortTypeDep;
        public FormGroups(IGroupLogic groupLogic)
        {
            InitializeComponent();
            _groupLogic = groupLogic;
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

        private void buttonNoSort_Click(object sender, EventArgs e)
        {
            var currentList = (List<GroupViewModel>)dataGridViewGroups.DataSource;
            currentList = currentList.OrderBy(b => b.Id).ToList();
            dataGridViewGroups.DataSource = currentList;
        }

        private void buttonGroupSort_Click(object sender, EventArgs e)
        {
            var currentList = (List<GroupViewModel>)dataGridViewGroups.DataSource;
            if (_sortTypeGroup%2==0)
            {
                currentList = currentList.OrderBy(b => b.Name).ToList();
                dataGridViewGroups.DataSource = currentList;
            }
            else
            {
                currentList = currentList.OrderByDescending(b => b.Name).ToList();
                dataGridViewGroups.DataSource = currentList;
            }
            _sortTypeGroup++;
        }

        private void buttonDepSort_Click(object sender, EventArgs e)
        {
            var currentList = (List<GroupViewModel>)dataGridViewGroups.DataSource;
            if (_sortTypeDep%2==0)
            {
                currentList = currentList.OrderBy(b => b.DepartmentName).ToList();
                dataGridViewGroups.DataSource = currentList;
            }
            else
            {
                currentList = currentList.OrderByDescending(b => b.DepartmentName).ToList();
                dataGridViewGroups.DataSource = currentList;
            }
            _sortTypeDep++;
        }
    }
}
