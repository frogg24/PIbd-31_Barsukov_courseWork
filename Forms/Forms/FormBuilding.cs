using Contracts.BindingModels;
using Contracts.ViewModels;
using Database.Models;
using DesctopSheduleManager.Utilities;
using System.Net.Http.Json;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Forms
{
    public partial class FormBuilding : Form
    {
        private readonly HttpClient _client;
        private int? _id;

        public int Id { set { _id = value; } }
        public FormBuilding()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }
        private async void FormBuilding_Load(object sender, EventArgs e)
        {
            if (_id.HasValue)
            {
                try
                {
                    //var view = _logic.ReadElement(new ComponentSearchModel { Id = _id.Value });
                    var buildings = await _client.GetFromJsonAsync<List<BuildingViewModel>>($"api/Building/GetList?id={_id}");
                    if (buildings != null && buildings.Count == 1)
                    {
                        numberText.Text = buildings[0].Number.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private async void buttonSave_Click(object sender, EventArgs e)
        {
            int number = 0;
            if (string.IsNullOrWhiteSpace(numberText.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            try
            {
                number = int.Parse(numberText.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("В номере корпуса могуть присутствовать только цифры");
                return;
            }

            BuildingBindingModel newBuilding = new BuildingBindingModel()
            {
                Number = number
            };

            if (_id.HasValue)
            {
                newBuilding.Id = _id.Value;
                await _client.PutAsJsonAsync("api/Building/UpdateBuilding", newBuilding);
            }
            else
            {
                await _client.PostAsJsonAsync("api/Building/CreateBuilding", newBuilding);
            }
            MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
