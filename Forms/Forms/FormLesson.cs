using Contracts.BindingModels;
using Contracts.SearchModels;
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
    public partial class FormLesson : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormLesson> _logger;
        private int? _time;
        private int? _groupId;
        private DayOfWeek? _day;

        public int time { set { _time = value; } }
        public int groupId { set { _groupId = value; } }
        public DayOfWeek day { set { _day = value; } }

        public FormLesson(ILogger<FormLesson> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма создания урока инициализирована");
        }

        private void FormLesson_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Загрузка формы создания урока (Группа: {GroupId}, День: {Day}, Время: {Time})", _groupId, _day, _time);
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogInformation("Загрузка доступных аудиторий и предметов");

                var rooms = await _client.GetFromJsonAsync<List<RoomViewModel>>("api/Room/GetList?available=true");
                comboBoxRoom.Items.Clear();
                foreach (RoomViewModel r in rooms)
                {
                    comboBoxRoom.Items.Add(r);
                }
                comboBoxRoom.DisplayMember = "DisplayString";
                _logger.LogInformation("Загружено {RoomCount} доступных аудиторий", rooms.Count);

                var subs = await _client.GetFromJsonAsync<List<SubjectViewModel>>("api/Subject/GetList");
                comboBoxSubject.Items.Clear();
                foreach (SubjectViewModel s in subs)
                {
                    comboBoxSubject.Items.Add(s);
                }
                comboBoxSubject.DisplayMember = "Title";
                _logger.LogInformation("Загружено {SubjectCount} предметов", subs.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке данных для формы урока");
                MessageBox.Show("Произошла ошибка при загрузке данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxRoom.SelectedItem == null || comboBoxSubject.SelectedItem == null)
                {
                    _logger.LogWarning("Попытка сохранения урока без выбора аудитории или предмета");
                    MessageBox.Show("Выберите аудиторию и предмет", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int roomId = ((RoomViewModel)comboBoxRoom.SelectedItem).Id;
                int subId = ((SubjectViewModel)comboBoxSubject.SelectedItem).Id;
                string subjectTitle = ((SubjectViewModel)comboBoxSubject.SelectedItem).Title;

                _logger.LogInformation("Попытка создания урока (Аудитория: {RoomId}, Предмет: {SubjectId} '{SubjectTitle}')", roomId, subId, subjectTitle);

                // Проверка занятости аудитории
                var lessons = await _client.GetFromJsonAsync<List<LessonViewModel>>($"api/Lesson/GetList?roomid={roomId}&day={_day}&time={_time}");

                if (lessons.Count != 0)
                {
                    if (lessons[0].SubjectTitle != subjectTitle)
                    {
                        _logger.LogWarning("Аудитория {RoomId} уже занята в это время другим предметом", roomId);
                        MessageBox.Show("Аудитория занята в это время", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                LessonBindingModel newLesson = new LessonBindingModel()
                {
                    RoomId = roomId,
                    SubjectId = subId,
                    Time = _time.Value,
                    Day = _day.Value,
                };

                var response = await _client.PostAsJsonAsync("api/Lesson/CreateLesson", newLesson);

                if (response.IsSuccessStatusCode)
                {
                    var createdLesson = await response.Content.ReadFromJsonAsync<LessonBindingModel>();
                    int newId = createdLesson.Id;

                    _logger.LogInformation("Урок успешно создан (ID: {LessonId})", newId);

                    LessonGroupBindingModel lessonGroup = new LessonGroupBindingModel()
                    {
                        GroupId = _groupId.Value,
                        LessonId = newId,
                    };

                    var response1 = await _client.PostAsJsonAsync("api/Lesson/AddLessonGroup", lessonGroup);

                    if (response1.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("Группа {GroupId} успешно привязана к уроку {LessonId}", _groupId, newId);
                        MessageBox.Show($"Урок успешно создан (ID: {newId})", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        var error = await response1.Content.ReadAsStringAsync();
                        _logger.LogError("Ошибка при привязке группы к уроку: {Error}", error);
                        MessageBox.Show($"Ошибка привязки группы: {error}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Ошибка создания урока: {Error}", error);
                    MessageBox.Show($"Ошибка: {error}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении урока");
                MessageBox.Show("Произошла ошибка при сохранении урока", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}