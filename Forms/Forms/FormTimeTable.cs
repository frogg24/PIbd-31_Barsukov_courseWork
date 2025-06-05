using Contracts.BindingModels;
using Contracts.ViewModels;
using Database.Models;
using DesctopSheduleManager.Utilities;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Net.Http.Json;

namespace Forms
{
    public partial class FormTimeTable : Form
    {
        private readonly HttpClient _client;
        private readonly ILogger<FormTimeTable> _logger;
        private GroupBindingModel _selectedGroup;

        public FormTimeTable(ILogger<FormTimeTable> logger)
        {
            InitializeComponent();
            _client = ApiClient.Instance;
            _logger = logger;
            _logger.LogInformation("Форма расписания инициализирована");
        }

        private void FormTimeTable_Load(object sender, EventArgs e)
        {
            _logger.LogInformation("Загрузка формы расписания");
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                _logger.LogInformation("Загрузка списка групп");
                var groups = await _client.GetFromJsonAsync<List<GroupBindingModel>>("api/Group/GetList");
                comboBoxGroup.Items.Clear();

                comboBoxGroup.DisplayMember = "Name";
                foreach (GroupBindingModel group in groups)
                {
                    comboBoxGroup.Items.Add(group);
                }
                _logger.LogInformation("Загружено {GroupCount} групп", groups.Count);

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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке данных расписания");
                MessageBox.Show("Ошибка загрузки данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (comboBoxGroup.SelectedIndex == -1)
                {
                    _logger.LogWarning("Попытка добавления пары без выбранной группы");
                    MessageBox.Show("Сначала выберете группу", "", MessageBoxButtons.OK);
                    return;
                }

                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    string columnName = dataGridView1.Columns[e.ColumnIndex].HeaderText;
                    DayOfWeek day = (DayOfWeek)(e.ColumnIndex + 1);
                    int time = e.RowIndex + 1;

                    _logger.LogInformation("Открытие формы добавления пары. Группа: {GroupName}, День: {Day}, Время: {Time}", _selectedGroup.Name, day, time);

                    var service = Program.ServiceProvider?.GetService(typeof(FormLesson));
                    if (service is FormLesson form)
                    {
                        form.day = day;
                        form.time = time;
                        form.groupId = _selectedGroup.Id;

                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            _logger.LogInformation("Пара успешно добавлена");
                            LoadGroupSchedule(_selectedGroup);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении пары");
                MessageBox.Show("Ошибка при добавлении пары", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void comboBoxGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxGroup.SelectedItem is GroupBindingModel selectedGroup)
                {
                    _selectedGroup = selectedGroup;
                    _logger.LogInformation("Выбрана группа: {GroupName} (ID: {GroupId})",
                        selectedGroup.Name, selectedGroup.Id);
                    await LoadGroupSchedule(selectedGroup);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при выборе группы");
            }
        }

        private async Task LoadGroupSchedule(GroupBindingModel group)
        {
            try
            {
                if (group == null) return;

                _logger.LogInformation("Загрузка расписания для группы: {GroupName}", group.Name);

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

                _logger.LogInformation("Загружено {LessonCount} пар для группы", filteredLessons.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке расписания группы");
                MessageBox.Show("Ошибка загрузки расписания", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.Button != MouseButtons.Right) return;

                if (comboBoxGroup.SelectedIndex == -1)
                {
                    _logger.LogWarning("Попытка удаления пары без выбранной группы");
                    MessageBox.Show("Сначала выберете группу", "", MessageBoxButtons.OK);
                    return;
                }

                if (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value == null) return;

                if (MessageBox.Show("Удалить выбранную пару?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                    {
                        DayOfWeek day = (DayOfWeek)(e.ColumnIndex + 1);
                        int time = e.RowIndex + 1;

                        _logger.LogInformation("Удаление пары. Группа: {GroupName}, День: {Day}, Время: {Time}", _selectedGroup.Name, day, time);

                        var lesson = await _client.GetFromJsonAsync<List<LessonViewModel>>($"api/Lesson/GetList?day={day}&time={time}&groupid={_selectedGroup.Id}");

                        if (lesson != null && lesson.Count == 1)
                        {
                            await _client.DeleteAsync($"api/Lesson/DeleteLesson/{lesson[0].Id}");
                            _logger.LogInformation("Пара успешно удалена");
                            await LoadGroupSchedule(_selectedGroup);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении пары");
                MessageBox.Show("Ошибка при удалении пары", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonANAL_Click(object sender, EventArgs e)
        {
            try
            {
                //string selectedFontStyle = "none";
                //var service1 = Program.ServiceProvider?.GetService(typeof(FormPrintSettings));
                //if (service1 is FormPrintSettings form1)
                //{
                //    if (form1.ShowDialog() == DialogResult.OK)
                //    {
                //        selectedFontStyle = form1.SelectedFontStyle;
                //    }
                //}

                _logger.LogInformation("Генерация аналитического отчета");
                var response = await _client.GetAsync("api/Report/CreateAnal");

                if (response.IsSuccessStatusCode)
                {
                    var bytes = await response.Content.ReadAsByteArrayAsync();
                    _logger.LogInformation("Отчет успешно сгенерирован, размер: {FileSize} байт", bytes.Length);

                    SaveFileDialog saveDialog = new SaveFileDialog
                    {
                        Filter = "PDF Files|*.pdf",
                        DefaultExt = ".pdf",
                        AddExtension = true
                    };

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = saveDialog.FileName;
                        File.WriteAllBytes(saveDialog.FileName, bytes);
                        _logger.LogInformation("Отчет сохранен: {FilePath}", filePath);
                        MessageBox.Show("Файл успешно сохранен!");
                        Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                    }
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Ошибка генерации отчета: {Error}", error);
                    MessageBox.Show($"Ошибка: {error}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при генерации аналитического отчета");
                MessageBox.Show("Ошибка генерации отчета", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}