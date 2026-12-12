using Tech_Support_Library;
using System.Drawing;

namespace Tech_Support_Forms
{
    public partial class MainForm : Form
    {
        private IRequestCommunication user = null!;
        private List<SupportRequest> allRequests = new List<SupportRequest>();
        private int section;
        private bool updating;
        private bool IsClient { get { return user.Role == CommunicationRole.Client; } }

        public MainForm()
        {
            InitializeComponent();
            Ui.AddColumn(requestsGrid, "Number", "№", 45, 50);
            Ui.AddColumn(requestsGrid, "Description", "Описание проблемы", 220, 160);
            Ui.AddColumn(requestsGrid, "Type", "Тип", 105, 90);
            Ui.AddColumn(requestsGrid, "Target", "Оборудование / ПО", 120, 110);
            Ui.AddColumn(requestsGrid, "Priority", "Приоритет", 75, 75);
            Ui.AddColumn(requestsGrid, "Status", "Статус", 85, 80);
            Ui.AddColumn(requestsGrid, "Date", "Дата создания", 100, 105);
            Ui.AddColumn(requestsGrid, "Person", "Участник", 110, 110);
            requestsGrid.Columns["Date"]!.DefaultCellStyle.Format = "dd.MM.yy HH:mm";
            statusFilter.Items.AddRange(new object[] { "Все статусы", "Новая", "В работе", "Закрыта" });
            priorityFilter.Items.AddRange(new object[] { "Все приоритеты", "Низкий", "Средний", "Высокий" });
            statusFilter.SelectedIndex = 0;
            priorityFilter.SelectedIndex = 0;
        }

        public MainForm(IRequestCommunication user) : this()
        {
            this.user = user;
            titleLabel.Text = IsClient ? "Техническая поддержка" : "Рабочее место специалиста";
            userLabel.Text = $"{user.ParticipantName}  ·  ID {user.ParticipantId}";
            userLabel.TextAlign = ContentAlignment.MiddleRight;
            sectionLabel.Text = IsClient ? "Мои заявки" : "Новые заявки";
            openButton.Enabled = editButton.Enabled = deleteButton.Enabled = takeButton.Enabled = false;
            requestsGrid.Columns["Person"]!.HeaderText = IsClient ? "Специалист" : "Заявитель";
            createButton.Visible = IsClient;
            newTabButton.Visible = myTabButton.Visible = historyTabButton.Visible = referencesButton.Visible = !IsClient;
            editButton.Visible = deleteButton.Visible = IsClient;
            takeButton.Visible = !IsClient;
            statLabel0.Text = IsClient ? "Новые" : "Ожидают принятия";
            statLabel1.Text = IsClient ? "В работе" : "Мои активные";
            statLabel2.Text = IsClient ? "Закрытые" : "Мои выполненные";
            Shown += Form_Shown;
        }

        private void Form_Shown(object? sender, EventArgs e)
        {
            Reload();
        }

        private SupportRequest? SelectedRequest()
        {
            return requestsGrid.CurrentRow?.Tag as SupportRequest;
        }

        private void Reload()
        {
            if (user == null) return;
            int selected = SelectedRequest()?.RequestNumber ?? 0;
            try
            {
                UseWaitCursor = true;
                SupportRequestDB db = new SupportRequestDB();
                allRequests = IsClient ? db.GetRequestsByClient(user.ParticipantId) : db.GetRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                allRequests.Clear();
                statValue0.Text = statValue1.Text = statValue2.Text = "—";
                ApplyFilter();
                footerLabel.Text = "Не удалось загрузить заявки. Нажмите «Обновить».";
                return;
            }
            finally { UseWaitCursor = false; }
            int newCount = 0;
            int activeCount = 0;
            int closedCount = 0;
            foreach (SupportRequest request in allRequests)
            {
                if (request.Status == SupportRequest.RequestStatus.New && request.AssignedSpecialist == null) newCount++;
                if (IsClient || request.AssignedSpecialist?.SpecialistId == user.ParticipantId)
                {
                    if (request.Status == SupportRequest.RequestStatus.InProgress) activeCount++;
                    if (request.Status == SupportRequest.RequestStatus.Closed) closedCount++;
                }
            }
            statValue0.Text = newCount.ToString();
            statValue1.Text = activeCount.ToString();
            statValue2.Text = closedCount.ToString();
            ApplyFilter(selected);
        }

        private void ApplyFilter(int selected = 0)
        {
            if (user == null) return;
            string search = searchBox.Text.Trim();
            List<SupportRequest> filtered = new List<SupportRequest>();
            foreach (SupportRequest request in allRequests)
            {
                if (!IsClient)
                {
                    if (section == 0 && !Ui.CanTake(user, request)) continue;
                    if (section == 1 && !Ui.CanWork(user, request)) continue;
                    if (section == 2 && (request.AssignedSpecialist?.SpecialistId != user.ParticipantId || request.Status != SupportRequest.RequestStatus.Closed)) continue;
                }
                if (statusFilter.SelectedIndex > 0 && (int)request.Status != statusFilter.SelectedIndex - 1) continue;
                if (priorityFilter.SelectedIndex > 0 && (int)request.Priority != priorityFilter.SelectedIndex - 1) continue;
                if (search.Length > 0)
                {
                    string clientName = request.Client?.FullName ?? "";
                    string specialistName = request.AssignedSpecialist?.SpecialistName ?? "";
                    bool found = request.RequestNumber.ToString().Contains(search) || request.Description.Contains(search, StringComparison.OrdinalIgnoreCase) || Ui.Target(request).Contains(search, StringComparison.OrdinalIgnoreCase) || clientName.Contains(search, StringComparison.OrdinalIgnoreCase) || specialistName.Contains(search, StringComparison.OrdinalIgnoreCase);
                    if (!found) continue;
                }
                filtered.Add(request);
            }
            filtered.Sort(CompareRequests);
            updating = true;
            try
            {
                requestsGrid.Rows.Clear();
                foreach (SupportRequest request in filtered)
                {
                    int index = requestsGrid.Rows.Add(request.RequestNumber, request.Description.Replace('\n', ' ').Replace('\r', ' '), request.RequestType, Ui.Target(request), Ui.Priority(request.Priority), Ui.Status(request.Status), request.DateOfCreate, IsClient ? request.AssignedSpecialist?.SpecialistName ?? "Не назначен" : request.Client?.FullName ?? "—");
                    DataGridViewRow row = requestsGrid.Rows[index];
                    row.Tag = request;
                    if (request.Priority == SupportRequest.RequestPriority.High)
                        row.Cells["Priority"].Style.ForeColor = Color.FromArgb(170, 45, 45);
                    if (request.Status == SupportRequest.RequestStatus.Closed)
                        row.Cells["Status"].Style.ForeColor = Color.FromArgb(24, 110, 70);
                }
                if (selected > 0)
                {
                    foreach (DataGridViewRow row in requestsGrid.Rows)
                        if (row.Tag is SupportRequest request && request.RequestNumber == selected)
                        {
                            requestsGrid.CurrentCell = row.Cells[0];
                            break;
                        }
                }
            }
            finally { updating = false; }
            footerLabel.Text = filtered.Count == 0 ? "Заявок нет. Измените фильтры или обновите список." : $"Показано заявок: {filtered.Count}. Двойной щелчок — подробности.";
            UpdateButtons();
        }

        private int CompareRequests(SupportRequest first, SupportRequest second)
        {
            return second.RequestNumber.CompareTo(first.RequestNumber);
        }

        private bool CanEdit(SupportRequest request)
        {
            return user.Role == CommunicationRole.Client && request.Client?.ClientId == user.ParticipantId && request.Status == SupportRequest.RequestStatus.New && request.AssignedSpecialist == null;
        }

        private void UpdateButtons()
        {
            if (user == null || updating) return;
            SupportRequest? request = SelectedRequest();
            openButton.Enabled = request != null;
            editButton.Enabled = deleteButton.Enabled = request != null && CanEdit(request);
            takeButton.Visible = !IsClient && section == 0;
            takeButton.Enabled = request != null && Ui.CanTake(user, request);
        }

        private void SetSection(int value)
        {
            section = value;
            Ui.SelectTab(newTabButton, section == 0);
            Ui.SelectTab(myTabButton, section == 1);
            Ui.SelectTab(historyTabButton, section == 2);
            if (section == 0) sectionLabel.Text = "Новые заявки";
            else if (section == 1) sectionLabel.Text = "Мои заявки в работе";
            else sectionLabel.Text = "История выполненных заявок";
            statusFilter.SelectedIndex = 0;
            Reload();
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            if (!updating) ApplyFilter(SelectedRequest()?.RequestNumber ?? 0);
        }

        private void RequestsGrid_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void RequestsGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) OpenSelected();
        }

        private void NewTabButton_Click(object? sender, EventArgs e)
        {
            SetSection(0);
        }

        private void MyTabButton_Click(object? sender, EventArgs e)
        {
            SetSection(1);
        }

        private void HistoryTabButton_Click(object? sender, EventArgs e)
        {
            SetSection(2);
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            Reload();
        }

        private void LogoutButton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ResetButton_Click(object? sender, EventArgs e)
        {
            searchBox.Clear();
            statusFilter.SelectedIndex = priorityFilter.SelectedIndex = 0;
        }

        private void CreateButton_Click(object? sender, EventArgs e)
        {
            if (!IsClient) return;
            using (CreateRequestForm form = new CreateRequestForm(user.ParticipantId))
                if (form.ShowDialog(this) == DialogResult.OK) Reload();
        }

        private void OpenSelected()
        {
            SupportRequest? request = SelectedRequest();
            if (request == null) return;
            using (RequestDetailsForm form = new RequestDetailsForm(user, request.RequestNumber))
                form.ShowDialog(this);
            Reload();
        }

        private void OpenButton_Click(object? sender, EventArgs e)
        {
            OpenSelected();
        }

        private void EditButton_Click(object? sender, EventArgs e)
        {
            SupportRequest? request = SelectedRequest();
            if (request == null || !CanEdit(request)) return;
            using (CreateRequestForm form = new CreateRequestForm(user.ParticipantId, request.RequestNumber))
                if (form.ShowDialog(this) == DialogResult.OK) Reload();
        }

        private void DeleteButton_Click(object? sender, EventArgs e)
        {
            SupportRequest? request = SelectedRequest();
            if (request == null || !CanEdit(request)) return;
            if (MessageBox.Show(this, $"Удалить новую заявку №{request.RequestNumber}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                UseWaitCursor = true;
                SupportRequest current = Ui.GetRequest(request.RequestNumber);
                if (!CanEdit(current)) throw new InvalidOperationException("Можно удалить только свою новую заявку.");
                new SupportRequestDB().DeleteRequest(current.RequestNumber);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { UseWaitCursor = false; }
            Reload();
        }

        private void TakeButton_Click(object? sender, EventArgs e)
        {
            SupportRequest? request = SelectedRequest();
            if (request == null || !Ui.CanTake(user, request)) return;
            try
            {
                UseWaitCursor = true;
                Ui.TakeRequest(user, request.RequestNumber);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Reload();
                return;
            }
            finally { UseWaitCursor = false; }
            SetSection(1);
            footerLabel.Text = $"Заявка №{request.RequestNumber} принята в работу.";
        }

        private void ReferencesButton_Click(object? sender, EventArgs e)
        {
            if (IsClient) return;
            using (ReferenceDataForm form = new ReferenceDataForm(user.ParticipantId))
                form.ShowDialog(this);
            Reload();
        }
    }
}
