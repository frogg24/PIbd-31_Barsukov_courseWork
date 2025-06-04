using Contracts.BindingModels;
using Contracts.ViewModels;
using Database.Models;
using DesctopSheduleManager.Utilities;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Diagnostics;
using System.Net.Http.Json;

namespace Forms
{
    public partial class FormTimeTable : Form
    {
        private readonly HttpClient _client;
        private GroupBindingModel _selectedGroup;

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
                    form.groupId = _selectedGroup.Id; // Используем сохраненную группу

                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadGroupSchedule(_selectedGroup); // Обновляем расписание для текущей группы
                    }
                }
            }
        }

        private async void comboBoxGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxGroup.SelectedItem is GroupBindingModel selectedGroup)
            {
                _selectedGroup = selectedGroup; // Сохраняем выбранную группу
                await LoadGroupSchedule(selectedGroup);
            }
        }

        private async Task LoadGroupSchedule(GroupBindingModel group)
        {
            if (group == null) return;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Value = null;
                }
            }

            var lessons = await _client.GetFromJsonAsync<List<LessonGroupViewModel>>($"api/Lesson/GetListLG?groupid={group.Id}");
            var lessonIds = lessons.Select(lg => lg.LessonId).Distinct().ToList();
            var allLessons = await _client.GetFromJsonAsync<List<LessonViewModel>>("api/Lesson/GetList");
            var filteredLessons = allLessons.Where(lesson => lessonIds.Contains(lesson.Id)).ToList();

            foreach (var l in filteredLessons)
            {
                int dayNumber = (int)l.Day - 1;
                dataGridView1.Rows[l.Time - 1].Cells[dayNumber].Style.WrapMode = DataGridViewTriState.True;
                dataGridView1.Rows[l.Time - 1].Cells[dayNumber].Value = $"{l.SubjectTitle}\n{l.RoomNumber}";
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

            if (MessageBox.Show("Удалить выбранную пару?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    string columnName = dataGridView1.Columns[e.ColumnIndex].HeaderText;

                    DayOfWeek day = (DayOfWeek)(e.ColumnIndex + 1);
                    int time = e.RowIndex + 1;

                    var lesson = await _client.GetFromJsonAsync<List<LessonViewModel>>($"api/Lesson/GetList?day={day}&time={time}&groupid={_selectedGroup.Id}");

                    if (lesson != null && lesson.Count == 1)
                    {
                        await _client.DeleteAsync($"api/Lesson/DeleteLesson/{lesson[0].Id}");
                        await LoadGroupSchedule(_selectedGroup); // Обновляем расписание для текущей группы
                    }
                }
            }
        }

        private async void buttonANAL_Click(object sender, EventArgs e)
        {
            var response = await _client.GetAsync("api/Report/CreateAnal");

            if (response.IsSuccessStatusCode)
            {
                var bytes = await response.Content.ReadAsByteArrayAsync();

                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PDF Files|*.pdf";
                saveDialog.DefaultExt = ".pdf";
                saveDialog.AddExtension = true;
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveDialog.FileName;
                    File.WriteAllBytes(saveDialog.FileName, bytes);
                    MessageBox.Show("Файл успешно сохранен!");
                    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                }
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Ошибка: {error}");
            }
        }
    }
}