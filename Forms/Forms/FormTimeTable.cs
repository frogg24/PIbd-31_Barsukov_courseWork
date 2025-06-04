
using Contracts.BindingModels;
using Contracts.ViewModels;
using Database.Models;
using DesctopSheduleManager.Utilities;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Net.Http.Json;

namespace Forms
{
    public partial class FormTimeTable : Form
    {
        private readonly HttpClient _client;
        public FormTimeTable()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private void FormTimeTable_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private async void LoadData()
        {
            var groups = await _client.GetFromJsonAsync<List<GroupBindingModel>>($"api/Group/GetList");
            comboBoxGroup.Items.Clear();

            comboBoxGroup.DisplayMember = "Name";
            foreach (GroupBindingModel group in groups)
            {
                comboBoxGroup.Items.Add(group);
            }

            dataGridView1.DefaultCellStyle.Font = new Font(
                dataGridView1.Font.FontFamily,
                12,
                dataGridView1.Font.Style
            );
            dataGridView1.Rows.Add(8);

            for (int i = 0; i < 8; i++)
            {
                dataGridView1.Rows[i].HeaderCell.Value = $"{i + 1}-я";
            }

            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Height = (dataGridView1.ClientRectangle.Height - dataGridView1.ColumnHeadersHeight) / dataGridView1.Rows.Count;
            }

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (comboBoxGroup.SelectedIndex == -1)
            {
                MessageBox.Show("Сначала выберете группу", "", MessageBoxButtons.OK);
                return;
            }
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string columnName = dataGridView1.Columns[e.ColumnIndex].HeaderText;

                DayOfWeek day = (DayOfWeek)(e.ColumnIndex + 1);
                int time = e.RowIndex + 1;

                var service = Program.ServiceProvider?.GetService(typeof(FormLesson));
                if (service is FormLesson form)
                {
                    form.day = day;
                    form.time = time;
                    form.groupId = ((GroupBindingModel)comboBoxGroup.SelectedItem).Id;

                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        Reload();
                    }
                }
            }
        }

        private async void comboBoxGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            int groupId = ((GroupBindingModel)comboBoxGroup.SelectedItem).Id;
            var lessons = await _client.GetFromJsonAsync<List<LessonGroupViewModel>>($"api/Lesson/GetListLG?groupid={groupId}");
            var lessonIds = lessons.Select(lg => lg.LessonId).Distinct().ToList();
            var allLessons = await _client.GetFromJsonAsync<List<LessonViewModel>>("api/Lesson/GetList");
            var filteredLessons = allLessons.Where(lesson => lessonIds.Contains(lesson.Id)).ToList();


            Reload();

            foreach (var l in filteredLessons)
            {
                //MessageBox.Show($"пара: {l.Time}; день: {l.Day}; аудитория: {l.RoomNumber}; предмет: {l.SubjectTitle}");
                int dayNumber = (int)l.Day - 1;

                dataGridView1.Rows[l.Time - 1].Cells[dayNumber].Style.WrapMode = DataGridViewTriState.True;
                dataGridView1.Rows[l.Time -1].Cells[dayNumber].Value = $"{l.SubjectTitle}\n{l.RoomNumber}";
            }
        }

        private void Reload()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Value = null;
                }
            }
        }

        private async void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
            {
               return;
            }
            if (comboBoxGroup.SelectedIndex == -1)
            {
                MessageBox.Show("Сначала выберете группу", "", MessageBoxButtons.OK);
                return;
            }
            if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value == null)
            {
                return;
            }

            if (MessageBox.Show("Удалить выбранную  пару?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    string columnName = dataGridView1.Columns[e.ColumnIndex].HeaderText;

                    DayOfWeek day = (DayOfWeek)(e.ColumnIndex + 1);
                    int time = e.RowIndex + 1;

                    int gid = ((GroupBindingModel)comboBoxGroup.SelectedItem).Id;



                    var lesson = await _client.GetFromJsonAsync<List<LessonViewModel>>($"api/Lesson/GetList?day={day}&time={time}&groupid={gid}");

                    if (lesson != null && lesson.Count == 1)
                    {
                        MessageBox.Show(lesson[0].Id.ToString());
                        await _client.DeleteAsync($"api/Lesson/DeleteLesson/{lesson[0].Id}");
                        Reload();
                    }
                }
            }
        }
    }
}
