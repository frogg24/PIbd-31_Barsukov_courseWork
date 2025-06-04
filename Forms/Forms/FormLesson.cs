using Contracts.BindingModels;
using Contracts.SearchModels;
using Contracts.ViewModels;
using Database.Models;
using DesctopSheduleManager.Utilities;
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
        private int? _time;
        private int? _groupId;
        private DayOfWeek? _day;
        private readonly HttpClient _client;

        public int time { set { _time = value; } }
        public int groupId { set { _groupId = value; } }
        public DayOfWeek day { set { _day = value; } }
        public FormLesson()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private void FormLesson_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private async void LoadData()
        {
            var rooms = await _client.GetFromJsonAsync<List<RoomViewModel>>($"api/Room/GetList?available=true");
            comboBoxRoom.Items.Clear();
            foreach (RoomViewModel r in rooms)
            {
                comboBoxRoom.Items.Add(r);
            }
            comboBoxRoom.DisplayMember = "DisplayString";

            var subs = await _client.GetFromJsonAsync<List<SubjectViewModel>>($"api/Subject/GetList");
            comboBoxSubject.Items.Clear();
            foreach (SubjectViewModel s in subs)
            {
                comboBoxSubject.Items.Add(s);
            }
            comboBoxSubject.DisplayMember = "Title";
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            //MessageBox.Show($"{_groupId}, {((RoomViewModel)comboBoxRoom.SelectedItem).Id}, {((SubjectViewModel)comboBoxSubject.SelectedItem).Id}");
            int roomId = ((RoomViewModel)comboBoxRoom.SelectedItem).Id;
            int subId = ((SubjectViewModel)comboBoxSubject.SelectedItem).Id;

            
            //Проверка на то что две разных дисциплины не могут проводится в одной аудитории в разное время.
            var lessons = await _client.GetFromJsonAsync<List<LessonViewModel>>($"api/Lesson/GetList?roomid={roomId}&day={_day}&time={_time}");
            if (lessons.Count != 0)
            {
                if (lessons[0].SubjectTitle != comboBoxSubject.SelectedItem)
                {
                    MessageBox.Show("Аудитория занята в это время", "", MessageBoxButtons.OK);
                    return;
                }
            }

            LessonBindingModel newles = new LessonBindingModel()
            {
                RoomId = roomId,
                SubjectId = subId,
                Time = _time.Value,
                Day = _day.Value,
            };

            var response = await _client.PostAsJsonAsync("api/Lesson/CreateLesson", newles);

            if (response.IsSuccessStatusCode)
            {
                var createdLesson = await response.Content.ReadFromJsonAsync<LessonBindingModel>();
                int newId = createdLesson.Id; // Получаем Id

                MessageBox.Show($"Создан урок с ID: {newId}");
                LessonGroupBindingModel lessonGroup = new LessonGroupBindingModel()
                {
                    GroupId = _groupId.Value,
                    LessonId = newId,
                };
                var response1 = await _client.PostAsJsonAsync("api/Lesson/AddLessonGroup", lessonGroup);
                MessageBox.Show(response1.Content.ToString());
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Ошибка: {error}");
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
