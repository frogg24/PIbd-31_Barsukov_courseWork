using Contracts.BusinesLogicContracts;
using Contracts.ViewModels;
using DesctopSheduleManager.Utilities;
using System.Net.Http.Json;
using System.Runtime.ConstrainedExecution;
using System.Windows.Forms;

namespace Forms
{
    public partial class FormBuildings : Form
    {
        private IBuildingLogic _buildingLogic;
        private readonly HttpClient _client;
        private int _sortType;
        public FormBuildings(IBuildingLogic buildingLogic)
        {
            InitializeComponent();
            _buildingLogic = buildingLogic;
            _client = ApiClient.Instance;
            _sortType = 0;
        }

        private void FormBuildings_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private async void LoadData()
        {
            try
            {
                var buildings = await _client.GetFromJsonAsync<List<BuildingViewModel>>("api/Building/GetList");

                if (buildings != null)
                {
                    dataGridViewBuildings.DataSource = buildings;
                    dataGridViewBuildings.Columns["number"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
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
            int req = 0;
            try
            {
                if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
                {
                    req = int.Parse(textBoxSearch.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Поиск по НОМЕРУ корпуса должен быть только из цифр", "Ошибка", MessageBoxButtons.OK);
                return;
            }
            var buildings = await _client.GetFromJsonAsync<List<BuildingViewModel>>($"api/Building/GetList?number={req}");
            dataGridViewBuildings.DataSource = buildings;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormBuilding));
            if (service is FormBuilding form)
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
            if (dataGridViewBuildings.SelectedRows.Count == 1)
            {
                var service = Program.ServiceProvider?.GetService(typeof(FormBuilding));
                if (service is FormBuilding form)
                {
                    form.Id = Convert.ToInt32(dataGridViewBuildings.SelectedRows[0].Cells["Id"].Value);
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
            if (dataGridViewBuildings.SelectedRows.Count == 1)
            {
                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridViewBuildings.SelectedRows[0].Cells["Id"].Value);

                    try
                    {
                        var buildings = await _client.DeleteAsync($"api/Building/DeleteBuilding/{id}");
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
            if (dataGridViewBuildings.DataSource == null)
            {
                return;
            }

            var currentList = (List<BuildingViewModel>)dataGridViewBuildings.DataSource;
            if (_sortType%3 == 0)
            {
                currentList = currentList.OrderBy(b => b.Number).ToList();
                labelSortType.Text = "Сортировка по номеру корпуса (возрастание)";
            }
            else if (_sortType%3 == 1)
            {
                currentList = currentList.OrderByDescending(b => b.Number).ToList();
                labelSortType.Text = "Сортировка по номеру корпуса (убывание)";
            }
            else
            {
                currentList = currentList.OrderBy(b => b.Id).ToList();
                labelSortType.Text = "Нет сортировки";
            }

            dataGridViewBuildings.DataSource = currentList;
            _sortType++;
        }
    }
}
