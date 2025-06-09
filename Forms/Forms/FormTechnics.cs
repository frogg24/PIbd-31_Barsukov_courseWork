using Contracts.BusinesLogicContracts;
using Contracts.ViewModels;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormTechnics : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormTechnics> _logger;
        private int _sortType;

        public FormTechnics(ILogger<FormTechnics> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _sortType = 0;
            _logger.LogInformation("Форма списка техники инициализирована");
        }

        private void FormTechnics_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Загрузка формы списка техники");
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogInformation("Загрузка списка техники");
                var technics = await _client.GetFromJsonAsync<List<TechnicViewModel>>("api/Technic/GetList");

                if (technics != null)
                {
                    dataGridViewTechnics.DataSource = technics;
                    dataGridViewTechnics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridViewTechnics.Columns["id"].Visible = false;

                    dataGridViewTechnics.Columns["name"].FillWeight = 20;
                    dataGridViewTechnics.Columns["description"].FillWeight = 80;

                    dataGridViewTechnics.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dataGridViewTechnics.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    _logger.LogInformation("Загружено {TechnicCount} единиц техники", technics.Count);
                }
                else
                {
                    _logger.LogWarning("Список техники пуст");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке списка техники");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                _logger.LogInformation("Поиск с пустым запросом - загрузка полного списка");
                LoadData();
                return;
            }

            string req = textBoxSearch.Text;
            _logger.LogInformation("Поиск техники по названию: {SearchQuery}", req);

            try
            {
                var technics = await _client.GetFromJsonAsync<List<TechnicViewModel>>($"api/Technic/GetList?name={req}");
                dataGridViewTechnics.DataSource = technics;
                _logger.LogInformation("Найдено {TechnicCount} единиц техники", technics?.Count ?? 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске техники");
                MessageBox.Show("Ошибка при выполнении поиска", "Ошибка", MessageBoxButtons.OK);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы добавления техники");
            var service = Program.ServiceProvider?.GetService(typeof(FormTechnic));
            if (service is FormTechnic form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _logger.LogInformation("Техника успешно добавлена");
                    LoadData();
                    _sortType = 0;
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewTechnics.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewTechnics.SelectedRows[0].Cells["Id"].Value);
                _logger.LogInformation("Открытие формы редактирования техники (ID: {TechnicId})", id);

                var service = Program.ServiceProvider?.GetService(typeof(FormTechnic));
                if (service is FormTechnic form)
                {
                    form.Id = id;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _logger.LogInformation("Техника (ID: {TechnicId}) успешно обновлена", id);
                        LoadData();
                        _sortType = 0;
                    }
                }
            }
            else
            {
                _logger.LogWarning("Попытка редактирования без выбранной техники");
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewTechnics.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewTechnics.SelectedRows[0].Cells["Id"].Value);

                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _logger.LogInformation("Попытка удаления техники (ID: {TechnicId})", id);

                    try
                    {
                        await _client.DeleteAsync($"api/Technic/DeleteTechnic/{id}");
                        _logger.LogInformation("Техника (ID: {TechnicId}) успешно удалена", id);
                        LoadData();
                        _sortType = 0;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Ошибка при удалении техники (ID: {TechnicId})", id);
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    _logger.LogInformation("Удаление техники (ID: {TechnicId}) отменено пользователем", id);
                }
            }
            else
            {
                _logger.LogWarning("Попытка удаления без выбранной техники");
            }
        }

        private void buttonSort_Click(object sender, EventArgs e)
        {
            if (dataGridViewTechnics.DataSource == null)
            {
                _logger.LogWarning("Попытка сортировки пустого списка техники");
                return;
            }

            string sortType = _sortType % 2 == 0 ? "по алфавиту" : "по ID";
            _logger.LogInformation("Сортировка техники: {SortType}", sortType);

            var currentList = (List<TechnicViewModel>)dataGridViewTechnics.DataSource;
            currentList = _sortType % 2 == 0
                ? currentList.OrderBy(b => b.Name).ToList()
                : currentList.OrderBy(b => b.Id).ToList();

            dataGridViewTechnics.DataSource = currentList;
            labelSortType.Text = _sortType % 2 == 0 ? "Сортировка по алфавиту" : "Нет сортировки";
            _sortType++;
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Сброс поиска");
            LoadData();
        }
    }
}