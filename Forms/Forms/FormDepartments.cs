using BusinessLogic;
using Contracts.BusinesLogicContracts;
using Contracts.ViewModels;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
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
        private readonly HttpClient _client;
        private readonly ILogger<FormDepartments> _logger;
        private int _sortType;

        public FormDepartments(ILogger<FormDepartments> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _sortType = 0;
            _logger.LogInformation("Форма списка кафедр инициализирована");
        }

        private void FormDepartments_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Загрузка формы списка кафедр");
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogInformation("Начало загрузки списка кафедр");
                var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>("api/Department/GetList");

                if (deps != null)
                {
                    dataGridViewDepartments.DataSource = deps;
                    dataGridViewDepartments.Columns["name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewDepartments.Columns["id"].Visible = false;
                    _logger.LogInformation("Успешно загружено {DepartmentCount} кафедр", deps.Count);
                }
                else
                {
                    _logger.LogWarning("Получен пустой список кафедр");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке списка кафедр");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Начало поиска кафедры");

            if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                _logger.LogInformation("Поиск с пустым запросом - загрузка полного списка");
                LoadData();
                return;
            }

            string req = textBoxSearch.Text;
            _logger.LogInformation("Поиск кафедры по названию: {SearchQuery}", req);

            try
            {
                var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>($"api/Department/GetList?name={req}");
                dataGridViewDepartments.DataSource = deps;
                _logger.LogInformation("Найдено {DepartmentCount} кафедр по запросу '{SearchQuery}'", deps?.Count ?? 0, req);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске кафедры по запросу '{SearchQuery}'", req);
                MessageBox.Show("Произошла ошибка при поиске", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы добавления новой кафедры");
            var service = Program.ServiceProvider?.GetService(typeof(FormDepartment));
            if (service is FormDepartment form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _logger.LogInformation("Новая кафедра успешно добавлена");
                    LoadData();
                    _sortType = 0;
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewDepartments.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewDepartments.SelectedRows[0].Cells["Id"].Value);
                _logger.LogInformation("Открытие формы редактирования кафедры (ID: {DepartmentId})", id);

                var service = Program.ServiceProvider?.GetService(typeof(FormDepartment));
                if (service is FormDepartment form)
                {
                    form.Id = id;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _logger.LogInformation("Кафедра (ID: {DepartmentId}) успешно обновлена", id);
                        LoadData();
                        _sortType = 0;
                    }
                }
            }
            else
            {
                _logger.LogWarning("Попытка редактирования без выбранной кафедры");
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewDepartments.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewDepartments.SelectedRows[0].Cells["Id"].Value);

                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _logger.LogInformation("Попытка удаления кафедры (ID: {DepartmentId})", id);

                    try
                    {
                        var response = await _client.DeleteAsync($"api/Department/DeleteDepartment/{id}");
                        _logger.LogInformation("Кафедра (ID: {DepartmentId}) успешно удалена", id);
                        LoadData();
                        _sortType = 0;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Ошибка при удалении кафедры (ID: {DepartmentId})", id);
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    _logger.LogInformation("Удаление кафедры (ID: {DepartmentId}) отменено пользователем", id);
                }
            }
            else
            {
                _logger.LogWarning("Попытка удаления без выбранной кафедры");
            }
        }

        private void buttonSort_Click(object sender, EventArgs e)
        {
            if (dataGridViewDepartments.DataSource == null)
            {
                _logger.LogWarning("Попытка сортировки пустого списка кафедр");
                return;
            }

            var currentList = (List<DepartmentViewModel>)dataGridViewDepartments.DataSource;
            string sortType = _sortType % 2 == 0 ? "по алфавиту" : "по умолчанию (ID)";

            currentList = _sortType % 2 == 0
                ? currentList.OrderBy(b => b.Name).ToList()
                : currentList.OrderBy(b => b.Id).ToList();

            _logger.LogInformation("Сортировка списка кафедр: {SortType}", sortType);
            dataGridViewDepartments.DataSource = currentList;
            labelSortType.Text = _sortType % 2 == 0 ? "Сортировка по алфавиту" : "Нет сортировки";
            _sortType++;
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Сброс поиска");
            textBoxSearch.Text = "";
            LoadData();
        }
    }
}