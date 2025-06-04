using BusinessLogic;
using Contracts.BindingModels;
using Contracts.BusinesLogicContracts;
using Contracts.Other;
using Contracts.ViewModels;
using DesctopSheduleManager.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Forms
{
    public partial class FormRooms : Form
    {
        private readonly HttpClient _client;
        public FormRooms()
        {
            InitializeComponent();
            _client = ApiClient.Instance;
        }

        private void FormRooms_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void RightColumn()
        {

            var availableColumnIndex = dataGridViewRooms.Columns["available"].Index;

            if (dataGridViewRooms.Columns.Contains("available"))
            {
                dataGridViewRooms.Columns.Remove("available");

                if (dataGridViewRooms.Columns.Contains("availableString"))
                {
                    return;
                }
                var newColumn = new DataGridViewTextBoxColumn
                {
                    Name = "availableString",
                    HeaderText = "Эксплуатация",
                    DataPropertyName = "availableString",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    ReadOnly = true
                };

                dataGridViewRooms.Columns.Insert(availableColumnIndex, newColumn);

                dataGridViewRooms.CellFormatting += (sender, e) =>
                {
                    if (e.ColumnIndex == dataGridViewRooms.Columns["availableString"].Index && e.RowIndex >= 0)
                    {
                        if (dataGridViewRooms.Rows[e.RowIndex].DataBoundItem is RoomViewModel room)
                        {
                            e.Value = room.Available ? "В эксплуатации" : "Выведено из эксплуатации";
                            e.FormattingApplied = true;
                        }
                    }
                };
            }
        }
        private async void LoadData()
        {
            try
            {
                var rooms = await _client.GetFromJsonAsync<List<RoomViewModel>>("api/Room/GetList");
                var histories = await _client.GetFromJsonAsync<List<HistoryViewModel>>("api/History/GetList");

                if (rooms != null)
                {
                    dataGridViewRooms.DataSource = rooms;


                    dataGridViewRooms.Columns["number"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                    dataGridViewRooms.Columns["available"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dataGridViewRooms.Columns["available"].ReadOnly = true;

                    dataGridViewRooms.Columns["buildingid"].Visible = false;

                    dataGridViewRooms.Columns["buildingnumber"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                    RightColumn();

                    checkedListBoxAva.Items.Clear();
                    checkedListBoxBuilds.Items.Clear();
                    checkedListBoxAva.Items.Add("Выведено из эксплуатации");
                    checkedListBoxAva.Items.Add("В эксплуатации");

                    foreach (var room in rooms)
                    {
                        if (!checkedListBoxBuilds.Items.Contains(room.BuildingNumber))
                        {
                            checkedListBoxBuilds.Items.Add(room.BuildingNumber);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var service = Program.ServiceProvider?.GetService(typeof(FormRoom));
            if (service is FormRoom form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 1)
            {
                var service = Program.ServiceProvider?.GetService(typeof(FormRoom));
                if (service is FormRoom form)
                {
                    form.Id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 1)
            {
                if (MessageBox.Show("Удалить запись?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);

                    try
                    {
                        var technics = await _client.DeleteAsync($"api/Room/DeleteRoom/{id}");
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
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
            var groups = await _client.GetFromJsonAsync<List<RoomViewModel>>($"api/Room/GetList?number={req}");
            dataGridViewRooms.DataSource = groups;
            RightColumn();
        }

        private async void buttonFilter_Click(object sender, EventArgs e)
        {
            try
            {
                var builds = await _client.GetFromJsonAsync<List<BuildingViewModel>>("api/Building/GetList");
                var rooms = await _client.GetFromJsonAsync<List<RoomViewModel>>("api/Room/GetList");

                if (builds == null || rooms == null) return;


                var selectedBuildNumbers = new List<string>();
                foreach (var item in checkedListBoxBuilds.CheckedItems)
                {
                    selectedBuildNumbers.Add(item.ToString());
                }


                var buildingFilter = selectedBuildNumbers.Any()
                    ? builds.Where(b => selectedBuildNumbers.Contains(b.Number.ToString())).ToList()
                    : builds;

                var buildingIds = buildingFilter.Select(b => b.Id).ToList();


                var selectedStatuses = new List<bool>();
                foreach (var item in checkedListBoxAva.CheckedItems)
                {
                    switch (item.ToString())
                    {
                        case "В эксплуатации":
                            selectedStatuses.Add(true);
                            break;
                        case "Выведено из эксплуатации":
                            selectedStatuses.Add(false);
                            break;
                    }
                }

                var statusFilter = selectedStatuses.Any()
                    ? selectedStatuses
                    : new List<bool> { true, false };


                var filteredRooms = rooms
                    .Where(r => buildingIds.Contains(r.BuildingId))
                    .Where(r => statusFilter.Contains(r.Available))
                    .ToList();

                dataGridViewRooms.DataSource = filteredRooms;
                RightColumn();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка фильтрации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonAv_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
            int num = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
            int bId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingId"].Value);
            int bN = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingNumber"].Value);

            if (dataGridViewRooms.SelectedRows[0].Cells["availableString"].FormattedValue.ToString() == "В эксплуатации")
            {
                MessageBox.Show("Аудитория уже в эксплуатации", "", MessageBoxButtons.OK);
                return;
            }

            RoomBindingModel newRoom = new RoomBindingModel()
            {
                Id = Id,
                Number = num,
                Available = true,
                BuildingId = bId
            };

            await _client.PutAsJsonAsync("api/Room/UpdateRoom", newRoom);

            CreateDoc(Id, num, bN, 1);

            LoadData();
        }

        private async void buttonNotAv_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
            int num = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
            int bId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingId"].Value);
            int bN = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingNumber"].Value);

            if (dataGridViewRooms.SelectedRows[0].Cells["availableString"].FormattedValue.ToString() == "Выведено из эксплуатации")
            {
                MessageBox.Show("Аудитория уже выведена из эксплуатации", "", MessageBoxButtons.OK);
                return;
            }


            RoomBindingModel newRoom = new RoomBindingModel()
            {
                Id = Id,
                Number = num,
                Available = false,
                BuildingId = bId
            };

            await _client.PutAsJsonAsync("api/Room/UpdateRoom", newRoom);

            CreateDoc(Id, num, bN, 2);

            LoadData();
        }

        private void buttonAddTec_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 1)
            {
                var service = Program.ServiceProvider?.GetService(typeof(FormRoomTechnics));
                if (service is FormRoomTechnics form)
                {
                    form.roomNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
                    form.roomId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
                    form.buildNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingId"].Value);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
        }

        private void buttonHistory_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 1)
            {
                var service = Program.ServiceProvider?.GetService(typeof(FormHistory));
                if (service is FormHistory form)
                {
                    form.roomNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
                    form.roomId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
                    form.buildNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingId"].Value);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
        }

        private async void buttonRepair_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
            int num = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
            int bId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingId"].Value);
            int bN = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingNumber"].Value);

            if (dataGridViewRooms.SelectedRows[0].Cells["availableString"].FormattedValue.ToString() == "Выведено из эксплуатации")
            {
                var hist = await _client.GetFromJsonAsync<List<HistoryViewModel>>($"api/History/GetList?roomId={Id}");
                hist.Reverse();
                bool canRepair = true;
                foreach (var h in hist)
                {
                    if (h.Comment.Contains("введена в эксплуатацию"))
                    {
                        canRepair = true;
                        break;
                    }
                    if (h.EndDate.HasValue)
                    {
                        canRepair = false;
                        break;
                    }
                }
                if (!canRepair)
                {
                    MessageBox.Show("Аудитория уже в ремонте", "", MessageBoxButtons.OK);
                    return;
                }
            }

            RoomBindingModel newRoom = new RoomBindingModel()
            {
                Id = Id,
                Number = num,
                Available = false,
                BuildingId = bId
            };

            var service = Program.ServiceProvider?.GetService(typeof(FormRepair));
            DateTime? data = null;
            if (service is FormRepair form)
            {
                form.roomId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
                form.roomNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    await _client.PutAsJsonAsync("api/Room/UpdateRoom", newRoom);
                    data = form.d;
                    LoadData();
                }
            }

            CreateDoc(Id, num, bN, 3, data);
        }

        private async void CreateDoc(int Id, int num, int bId, int type, DateTime? dateEnd = null)
        {
            List<string> positions = new();
            List<string> names = new();

            var service = Program.ServiceProvider?.GetService(typeof(FormSigns));
            if (service is FormSigns form)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    positions = form.Positions;
                    names = form.Names;
                }
            }

            RoomReport rep = new RoomReport()
            {
                RoomId = Id,
                RoomNumber = num,
                BuildingNumber = bId,
                date = DateTime.Now,
                Type = type,
                dateEnd = dateEnd,
            };

            for (int i = 0; i < positions.Count; i++)
            {
                rep.signs.Add(new SignatureDto(positions[i], names[i]));
            }

            var response = await _client.PostAsJsonAsync("api/Report/CreateDocAV", rep);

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

        private void buttonCard_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.SelectedRows.Count == 1)
            {
                var service = Program.ServiceProvider?.GetService(typeof(FormCard));
                if (service is FormCard form)
                {
                    form.roomNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Number"].Value);
                    form.roomId = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["Id"].Value);
                    form.buildNumber = Convert.ToInt32(dataGridViewRooms.SelectedRows[0].Cells["BuildingId"].Value);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
        }
    }
}
