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
    public partial class FormGroup : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormGroup> _logger;
        private int? _id;

        public int Id { set { _id = value; } }

        public FormGroup(ILogger<FormGroup> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма работы с группой инициализирована");
        }

        private async void FormGroup_Load(object sender, EventArgs e)
        {
            try
            {
                _logger.LogInformation("Загрузка списка кафедр для выпадающего списка");
                var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>("api/Department/GetList");

                comboBoxDep.Items.Clear();
                foreach (DepartmentViewModel dep in deps)
                {
                    comboBoxDep.Items.Add(dep.Name.ToString());
                }
                _logger.LogInformation("Загружено {DepartmentCount} кафедр", deps.Count);

                if (_id.HasValue)
                {
                    _logger.LogInformation("Загрузка данных группы для редактирования (ID: {GroupId})", _id);
                    var groups = await _client.GetFromJsonAsync<List<GroupViewModel>>($"api/Group/GetList?id={_id}");

                    if (groups != null && groups.Count == 1)
                    {
                        textName.Text = groups[0].Name.ToString();
                        string depName = groups[0].DepartmentName.ToString();
                        comboBoxDep.SelectedItem = depName;
                        _logger.LogInformation("Данные группы загружены (ID: {GroupId}, Name: {GroupName}, Department: {DepartmentName})", _id, groups[0].Name, depName);
                    }
                    else
                    {
                        _logger.LogWarning("Не найдены данные группы для ID: {GroupId}", _id);
                    }
                }
                else
                {
                    _logger.LogInformation("Открыта форма для создания новой группы");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке данных формы");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            _logger.LogInformation("Начало сохранения данных группы (ID: {GroupId})", _id);

            if (string.IsNullOrWhiteSpace(textName.Text) || comboBoxDep.SelectedIndex == -1)
            {
                _logger.LogWarning("Попытка сохранения с незаполненными полями");
                MessageBox.Show("Заполните все поля");
                return;
            }

            try
            {
                string name = textName.Text;
                string depName = comboBoxDep.SelectedItem.ToString();

                _logger.LogInformation("Введенные данные: Name: {GroupName}, Department: {DepartmentName}", name, depName);

                var deps = await _client.GetFromJsonAsync<List<DepartmentViewModel>>($"api/Department/GetList?name={depName}");

                if (deps == null || deps.Count == 0)
                {
                    _logger.LogError("Не найдена кафедра с именем: {DepartmentName}", depName);
                    throw new Exception("Выбранная кафедра не найдена");
                }

                int depId = deps[0].Id;

                GroupBindingModel newGroup = new GroupBindingModel()
                {
                    Name = name,
                    DepartmentId = depId
                };

                if (_id.HasValue)
                {
                    newGroup.Id = _id.Value;
                    _logger.LogInformation("Отправка запроса на обновление группы (ID: {GroupId}, Name: {GroupName}, DepartmentId: {DepartmentId})", _id.Value, name, depId);
                    await _client.PutAsJsonAsync("api/Group/UpdateGroup", newGroup);
                    _logger.LogInformation("Группа успешно обновлена");
                }
                else
                {
                    _logger.LogInformation("Отправка запроса на создание группы (Name: {GroupName}, DepartmentId: {DepartmentId})", name, depId);
                    await _client.PostAsJsonAsync("api/Group/CreateGroup", newGroup);
                    _logger.LogInformation("Новая группа успешно создана");
                }

                MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении группы");
                MessageBox.Show("Произошла ошибка при сохранении. Проверьте введенные данные.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}