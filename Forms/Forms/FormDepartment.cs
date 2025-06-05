using Contracts.BindingModels;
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
    public partial class FormDepartment : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormDepartment> _logger;
        private int? _id;

        public int Id { set { _id = value; } }

        public FormDepartment(ILogger<FormDepartment> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма работы с кафедрой инициализирована");
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Начало сохранения данных кафедры (ID: {DepartmentId})", _id);

            if (string.IsNullOrWhiteSpace(textName.Text))
            {
                _logger.LogWarning("Попытка сохранения с пустым названием кафедры");
                MessageBox.Show("Заполните все поля");
                return;
            }

            string name = textName.Text;
            _logger.LogInformation("Введенное название кафедры: {DepartmentName}", name);

            DepartmentBindingModel newDepartment = new DepartmentBindingModel()
            {
                Name = name
            };

            try
            {
                if (_id.HasValue)
                {
                    newDepartment.Id = _id.Value;
                    _logger.LogInformation("Отправка запроса на обновление кафедры (ID: {DepartmentId}, Name: {DepartmentName})", _id.Value, name);
                    await _client.PutAsJsonAsync("api/Department/UpdateDepartment", newDepartment);
                    _logger.LogInformation("Кафедра успешно обновлена");
                }
                else
                {
                    _logger.LogInformation("Отправка запроса на создание новой кафедры (Name: {DepartmentName})", name);
                    await _client.PostAsJsonAsync("api/Department/CreateDepartment", newDepartment);
                    _logger.LogInformation("Новая кафедра успешно создана");
                }

                MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении кафедры (ID: {DepartmentId}, Name: {DepartmentName})", _id, name);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void FormDepartment_Load(object sender, EventArgs e)
        {
            if (_id.HasValue)
            {
                _logger.LogInformation("Загрузка данных кафедры для редактирования (ID: {DepartmentId})", _id);
                try
                {
                    var departments = await _client.GetFromJsonAsync<List<DepartmentViewModel>>($"api/Department/GetList?id={_id}");
                    if (departments != null && departments.Count == 1)
                    {
                        textName.Text = departments[0].Name.ToString();
                        _logger.LogInformation("Данные кафедры загружены (ID: {DepartmentId}, Name: {DepartmentName})", _id, departments[0].Name);
                    }
                    else
                    {
                        _logger.LogWarning("Не найдены данные кафедры для ID: {DepartmentId}", _id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при загрузке данных кафедры (ID: {DepartmentId})", _id);
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                _logger.LogInformation("Открыта форма для создания новой кафедры");
            }
        }
    }
}