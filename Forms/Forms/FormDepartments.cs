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
    public partial class FormDepartments : Form
    {
        private IDepartmentLogic _departmentLogic;
        private readonly HttpClient _client;
        private int _sortType;
        public FormDepartments(IDepartmentLogic departmentLogic)
        {
            InitializeComponent();
            _departmentLogic = departmentLogic;
            _client = ApiClient.Instance;
            _sortType = 0;
        }

        private void FormDepartments_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>("api/Department/GetList");

                if (deps != null)
                {
                    dataGridViewDepartments.DataSource = deps;
                    dataGridViewDepartments.Columns["name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>($"api/Department/GetList?name={req}");
            dataGridViewDepartments.DataSource = deps;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormDepartment));
            if (service is FormDepartment form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    _sortType = 0;
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewDepartments.SelectedRows.Count == 1)
            {
                var service = Program.ServiceProvider?.GetService(typeof(FormDepartment));
                if (service is FormDepartment form)
                {
                    form.Id = Convert.ToInt32(dataGridViewDepartments.SelectedRows[0].Cells["Id"].Value);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                        _sortType = 0;
                    }
                }
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            //TODO: Каскадное удаление
            if (dataGridViewDepartments.SelectedRows.Count == 1)
            {
                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridViewDepartments.SelectedRows[0].Cells["Id"].Value);

                    try
                    {
                        var deps = await _client.DeleteAsync($"api/Department/DeleteDepartment/{id}");
                        LoadData();
                        _sortType = 0;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void buttonSort_Click(object sender, EventArgs e)
        {
            if (dataGridViewDepartments.DataSource == null)
            {
                return;
            }

            var currentList = (List<DepartmentViewModel>)dataGridViewDepartments.DataSource;
            if (_sortType%2 == 0)
            {
                currentList = currentList.OrderBy(b => b.Name).ToList();
                labelSortType.Text = "Сортировка по алфавиту";
            }
            else
            {
                currentList = currentList.OrderBy(b => b.Id).ToList();
                labelSortType.Text = "Нет сортировки";
            }

            dataGridViewDepartments.DataSource = currentList;
            _sortType++;
        }
    }
}
