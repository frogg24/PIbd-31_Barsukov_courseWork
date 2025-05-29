using BusinessLogic;
using Contracts.BusinesLogicContracts;
using Contracts.ViewModels;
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
    public partial class FormSubjects : Form
    {
        private ISubjectLogic _subjectLogic;
        private readonly HttpClient _client;
        private int _sortType;
        public FormSubjects(ISubjectLogic subjectLogic)
        {
            InitializeComponent();
            _subjectLogic = subjectLogic;
            _client = ApiClient.Instance;
            _sortType = 0;
        }

        private void FormSubjects_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                var deps = await _client.GetFromJsonAsync<List<SubjectViewModel>>("api/Subject/GetList");

                if (deps != null)
                {
                    dataGridViewSubjects.DataSource = deps;
                    dataGridViewSubjects.Columns["title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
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
            string req = string.Empty;
            try
            {
                if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
                {
                    req = textBoxSearch.Text;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то не то", "Ошибка", MessageBoxButtons.OK);
                return;
            }
            var deps = await _client.GetFromJsonAsync<List<SubjectViewModel>>($"api/Subject/GetList?title={req}");
            dataGridViewSubjects.DataSource = deps;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormSubject));
            if (service is FormSubject form)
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
            if (dataGridViewSubjects.SelectedRows.Count == 1)
            {
                var service = Program.ServiceProvider?.GetService(typeof(FormSubject));
                if (service is FormSubject form)
                {
                    form.Id = Convert.ToInt32(dataGridViewSubjects.SelectedRows[0].Cells["Id"].Value);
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
            if (dataGridViewSubjects.SelectedRows.Count == 1)
            {
                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridViewSubjects.SelectedRows[0].Cells["Id"].Value);

                    try
                    {
                        var subs = await _client.DeleteAsync($"api/Subject/DeleteSubject/{id}");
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
            if (dataGridViewSubjects.DataSource == null)
            {
                return;
            }

            var currentList = (List<SubjectViewModel>)dataGridViewSubjects.DataSource;
            if (_sortType%2 == 0)
            {
                currentList = currentList.OrderBy(b => b.Title).ToList();
                labelSortType.Text = "Сортировка по алфавиту";
            }
            else
            {
                currentList = currentList.OrderBy(b => b.Id).ToList();
                labelSortType.Text = "Нет сортировки";
            }

            dataGridViewSubjects.DataSource = currentList;
            _sortType++;
        }
    }
}
