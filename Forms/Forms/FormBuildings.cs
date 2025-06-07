using Contracts.BusinesLogicContracts;
using Contracts.ViewModels;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Runtime.ConstrainedExecution;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormBuildings : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormBuildings> _logger;
        private int _sortType;

        public FormBuildings(ILogger<FormBuildings> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _sortType = 0;
            _logger.LogInformation("Форма списка корпусов инициализирована");
        }

        private void FormBuildings_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Начало загрузки формы списка корпусов");
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogInformation("Загрузка списка корпусов...");
                var buildings = await _client.GetFromJsonAsync<List<BuildingViewModel>>("api/Building/GetList");

                if (buildings != null)
                {
                    dataGridViewBuildings.DataSource = buildings;
                    dataGridViewBuildings.Columns["number"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewBuildings.Columns["id"].Visible = false;
                    _logger.LogInformation("Успешно загружено {BuildingCount} корпусов", buildings.Count);
                }
                else
                {
                    _logger.LogWarning("Получен пустой список корпусов");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке списка корпусов");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Начало поиска корпуса");

            if (string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                _logger.LogInformation("Поиск с пустым запросом - загрузка полного списка");
                LoadData();
                return;
            }

            int req = 0;
            try
            {
                req = int.Parse(textBoxSearch.Text);
                _logger.LogInformation("Поиск корпуса по номеру: {BuildingNumber}", req);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка парсинга номера корпуса для поиска: {SearchText}", textBoxSearch.Text);
                MessageBox.Show("Поиск по НОМЕРУ корпуса должен быть только из цифр", "Ошибка", MessageBoxButtons.OK);
                return;
            }

            try
            {
                var buildings = await _client.GetFromJsonAsync<List<BuildingViewModel>>($"api/Building/GetList?number={req}");
                dataGridViewBuildings.DataSource = buildings;
                _logger.LogInformation("Найдено {BuildingCount} корпусов по номеру {BuildingNumber}", buildings?.Count ?? 0, req);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске корпуса по номеру {BuildingNumber}", req);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Открытие формы добавления нового корпуса");
            var service = Program.ServiceProvider?.GetService(typeof(FormBuilding));
            if (service is FormBuilding form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _logger.LogInformation("Новый корпус успешно добавлен");
                    LoadData();
                    _sortType = 0;
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewBuildings.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewBuildings.SelectedRows[0].Cells["Id"].Value);
                _logger.LogInformation("Открытие формы редактирования корпуса (ID: {BuildingId})", id);

                var service = Program.ServiceProvider?.GetService(typeof(FormBuilding));
                if (service is FormBuilding form)
                {
                    form.Id = id;
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        _logger.LogInformation("Корпус (ID: {BuildingId}) успешно обновлен", id);
                        LoadData();
                        _sortType = 0;
                    }
                }
            }
            else
            {
                _logger.LogWarning("Попытка редактирования без выбранного корпуса");
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewBuildings.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dataGridViewBuildings.SelectedRows[0].Cells["Id"].Value);

                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _logger.LogInformation("Попытка удаления корпуса (ID: {BuildingId})", id);

                    try
                    {
                        var response = await _client.DeleteAsync($"api/Building/DeleteBuilding/{id}");
                        _logger.LogInformation("Корпус (ID: {BuildingId}) успешно удален", id);
                        LoadData();
                        _sortType = 0;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Ошибка при удалении корпуса (ID: {BuildingId})", id);
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    _logger.LogInformation("Удаление корпуса (ID: {BuildingId}) отменено пользователем", id);
                }
            }
            else
            {
                _logger.LogWarning("Попытка удаления без выбранного корпуса");
            }
        }

        private void buttonSort_Click(object sender, EventArgs e)
        {
            if (dataGridViewBuildings.DataSource == null)
            {
                _logger.LogWarning("Попытка сортировки пустого списка корпусов");
                return;
            }

            var currentList = (List<BuildingViewModel>)dataGridViewBuildings.DataSource;
            string sortType = "";

            if (_sortType%3 == 0)
            {
                currentList = currentList.OrderBy(b => b.Number).ToList();
                sortType = "по номеру (возрастание)";
            }
            else if (_sortType%3 == 1)
            {
                currentList = currentList.OrderByDescending(b => b.Number).ToList();
                sortType = "по номеру (убывание)";
            }
            else
            {
                currentList = currentList.OrderBy(b => b.Id).ToList();
                sortType = "по ID (стандартная)";
            }

            _logger.LogInformation("Сортировка списка корпусов: {SortType}", sortType);
            dataGridViewBuildings.DataSource = currentList;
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