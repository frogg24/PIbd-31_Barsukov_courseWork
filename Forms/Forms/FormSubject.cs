using Contracts.BindingModels;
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
    public partial class FormSubject : Form
    {
        private readonly HttpClient _client;
        private int? _id;
        public int Id { set { _id = value; } }
        public FormSubject()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            string name;
            if (string.IsNullOrWhiteSpace(textName.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }
            try
            {
                name = textName.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то не так, нормально вводить надо");
                return;
            }

            SubjectBindingModel newSubject = new SubjectBindingModel()
            {
                Title = name
            };

            if (_id.HasValue)
            {
                newSubject.Id = _id.Value;
                await _client.PutAsJsonAsync("api/Subject/UpdateSubject", newSubject);
            }
            else
            {
                await _client.PostAsJsonAsync("api/Subject/CreateSubject", newSubject);
            }
            MessageBox.Show("Сохранение", "", MessageBoxButtons.OK);
            DialogResult = DialogResult.OK;
            Close();
        }

        private async void FormSubject_Load(object sender, EventArgs e)
        {
            if (_id.HasValue)
            {
                try
                {
                    var subjects = await _client.GetFromJsonAsync<List<SubjectViewModel>>($"api/Subject/GetList?id={_id}");
                    if (subjects != null && subjects.Count == 1)
                    {
                        textName.Text = subjects[0].Title.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
