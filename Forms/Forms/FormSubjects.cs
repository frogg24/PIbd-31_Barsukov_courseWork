using BusinessLogic;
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
    public partial class FormSubjects : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormSubjects> _logger;
        private int _sortType;

        public FormSubjects(ILogger<FormSubjects> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _sortType = 0;
            _logger.LogInformation("Форма списка предметов инициализирована");
        }

        private void FormSubjects_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Загрузка формы списка предметов");
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogInformation("Загрузка списка предметов");
                var subjects = await _client.GetFromJsonAsync<List<SubjectViewModel>>("api/Subject/GetList");

                if (subjects != null)
                {
                    dataGridViewSubjects.DataSource = subjects;
                    dataGridViewSubjects.Columns["title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewSubjects.Columns["title"].Visible = false;
                    _logger.LogInformation("Загружено {SubjectCount} предметов", subjects.Count);
                }
                else
                {
                    _logger.LogWarning("Список предметов пуст");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке списка предметов");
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
            _logger.LogInformation("Поиск предметов по названию: {SearchQuery}", req);

            try
            {
                var subjects = await _client.GetFromJsonAsync<List<SubjectViewModel>>($"api/Subject/GetList?title={req}");
                dataGridViewSubjects.DataSource = subjects;
                _logger.LogInformation("Найдено {SubjectCount} предметов", subjects?.Count ?? 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске предметов");
                MessageBox.Show("Ошибка при выполнении поиска", "Ошибка", MessageBoxButtons.OK);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы добавления предмета");
            var service = Program.ServiceProvider?.GetService(typeof(FormSubject));
            if (service is FormSubject form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _logger.LogInformation("Предмет успешно добавлен");
                    LoadData();
                    _sortType = 0;
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewSubjects.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewSubjects.SelectedRows[0].Cells["Id"].Value);
                _logger.LogInformation("Открытие формы редактирования предмета (ID: {SubjectId})", id);

                var service = Program.ServiceProvider?.GetService(typeof(FormSubject));
                if (service is FormSubject form)
                {
                    form.Id = id;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _logger.LogInformation("Предмет (ID: {SubjectId}) успешно обновлен", id);
                        LoadData();
                        _sortType = 0;
                    }
                }
            }
            else
            {
                _logger.LogWarning("Попытка редактирования без выбранного предмета");
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewSubjects.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewSubjects.SelectedRows[0].Cells["Id"].Value);

                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _logger.LogInformation("Попытка удаления предмета (ID: {SubjectId})", id);

                    try
                    {
                        await _client.DeleteAsync($"api/Subject/DeleteSubject/{id}");
                        _logger.LogInformation("Предмет (ID: {SubjectId}) успешно удален", id);
                        LoadData();
                        _sortType = 0;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Ошибка при удалении предмета (ID: {SubjectId})", id);
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    _logger.LogInformation("Удаление предмета (ID: {SubjectId}) отменено пользователем", id);
                }
            }
            else
            {
                _logger.LogWarning("Попытка удаления без выбранного предмета");
            }
        }

        private void buttonSort_Click(object sender, EventArgs e)
        {
            if (dataGridViewSubjects.DataSource == null)
            {
                _logger.LogWarning("Попытка сортировки пустого списка предметов");
                return;
            }

            string sortType = _sortType % 2 == 0 ? "по алфавиту" : "по ID";
            _logger.LogInformation("Сортировка предметов: {SortType}", sortType);

            var currentList = (List<SubjectViewModel>)dataGridViewSubjects.DataSource;
            currentList = _sortType % 2 == 0
                ? currentList.OrderBy(b => b.Title).ToList()
                : currentList.OrderBy(b => b.Id).ToList();

            dataGridViewSubjects.DataSource = currentList;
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