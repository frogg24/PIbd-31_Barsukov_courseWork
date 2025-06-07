using BusinessLogic;
using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.ViewModels;
using Database.Models;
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
    public partial class FormGroups : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormGroups> _logger;
        private int _sortTypeGroup;
        private int _sortTypeDep;

        public FormGroups(ILogger<FormGroups> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _sortTypeGroup = 0;
            _sortTypeDep = 0;
            _logger.LogInformation("Форма списка групп инициализирована");
        }

        private void FormGroups_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Загрузка формы списка групп");
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogInformation("Начало загрузки данных групп и кафедр");
                var groups = await _client.GetFromJsonAsync<List<GroupViewModel>>("api/Group/GetList");
                var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>("api/Department/GetList");

                if (groups != null && deps != null)
                {
                    dataGridViewGroups.DataSource = groups;
                    dataGridViewGroups.Columns["name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewGroups.Columns["departmentid"].Visible = false;
                    dataGridViewGroups.Columns["id"].Visible = false;
                    dataGridViewGroups.Columns["departmentname"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                    checkedListBoxDeps.Items.Clear();
                    foreach (var dep in deps)
                    {
                        checkedListBoxDeps.Items.Add(dep.Name);
                    }
                    _logger.LogInformation("Успешно загружено {GroupCount} групп и {DepartmentCount} кафедр", groups.Count, deps.Count);
                }
                else
                {
                    _logger.LogWarning("Не удалось загрузить данные групп или кафедр");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке данных групп и кафедр");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы добавления новой группы");
            var service = Program.ServiceProvider?.GetService(typeof(FormGroup));
            if (service is FormGroup form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _logger.LogInformation("Новая группа успешно добавлена");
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
                int id = Convert.ToInt32(dataGridViewGroups.SelectedRows[0].Cells["Id"].Value);
                _logger.LogInformation("Открытие формы редактирования группы (ID: {GroupId})", id);

                var service = Program.ServiceProvider?.GetService(typeof(FormGroup));
                if (service is FormGroup form)
                {
                    form.Id = id;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _logger.LogInformation("Группа (ID: {GroupId}) успешно обновлена", id);
                        LoadData();
                        _sortTypeGroup = 0;
                        _sortTypeDep = 0;
                    }
                }
            }
            else
            {
                _logger.LogWarning("Попытка редактирования без выбранной группы");
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewGroups.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewGroups.SelectedRows[0].Cells["Id"].Value);

                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _logger.LogInformation("Попытка удаления группы (ID: {GroupId})", id);

                    try
                    {
                        var response = await _client.DeleteAsync($"api/Group/DeleteGroup/{id}");
                        _logger.LogInformation("Группа (ID: {GroupId}) успешно удалена", id);
                        LoadData();
                        _sortTypeGroup = 0;
                        _sortTypeDep = 0;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Ошибка при удалении группы (ID: {GroupId})", id);
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    _logger.LogInformation("Удаление группы (ID: {GroupId}) отменено пользователем", id);
                }
            }
            else
            {
                _logger.LogWarning("Попытка удаления без выбранной группы");
            }
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Начало поиска групп");

            if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                _logger.LogInformation("Поиск с пустым запросом - загрузка полного списка");
                LoadData();
                return;
            }

            string req = textBoxSearch.Text;
            _logger.LogInformation("Поиск групп по названию: {SearchQuery}", req);

            try
            {
                var groups = await _client.GetFromJsonAsync<List<GroupViewModel>>($"api/Group/GetList?name={req}");
                dataGridViewGroups.DataSource = groups;
                _logger.LogInformation("Найдено {GroupCount} групп по запросу '{SearchQuery}'", groups?.Count ?? 0, req);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске групп по запросу '{SearchQuery}'", req);
                MessageBox.Show("Произошла ошибка при поиске", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonFilter_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Применение фильтра по кафедрам");

            try
            {
                var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>("api/Department/GetList");
                var groups = await _client.GetFromJsonAsync<List<GroupViewModel>>("api/Group/GetList");

                List<string> selectedDeps = new List<string>();
                foreach (var dep in checkedListBoxDeps.CheckedItems)
                {
                    selectedDeps.Add(dep.ToString());
                }

                if (selectedDeps.Count == 0)
                {
                    _logger.LogInformation("Не выбрано ни одной кафедры - показываем все");
                    selectedDeps = checkedListBoxDeps.Items.Cast<string>().ToList();
                }

                var filteredDeps = deps.Where(d => selectedDeps.Contains(d.Name)).ToList();
                var filteredDepIds = filteredDeps.Select(d => d.Id).ToList();

                var filteredGroups = groups?.Where(g => filteredDepIds.Contains(g.DepartmentId)).ToList() ?? new List<GroupViewModel>();

                dataGridViewGroups.DataSource = filteredGroups;
                _logger.LogInformation("Применен фильтр по {DepartmentCount} кафедрам, найдено {GroupCount} групп", filteredDeps.Count, filteredGroups.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при фильтрации групп по кафедрам");
                MessageBox.Show("Произошла ошибка при фильтрации", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Сброс поиска");
            textBoxSearch.Text = "";
            LoadData();
        }

        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Сброс фильтра");
            for (int i = 0; i < checkedListBoxDeps.Items.Count; i++)
            {
                checkedListBoxDeps.SetItemChecked(i, false);
            }
            LoadData();
        }
    }
}