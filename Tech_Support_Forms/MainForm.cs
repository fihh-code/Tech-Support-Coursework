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
            Shown += (s, e) => Reload();
        }

        private SupportRequest? SelectedRequest()
        {
            return requestsGrid.CurrentRow?.Tag as SupportRequest;
        }

        private void Reload()
        {
            if (user == null) return;
            int selected = SelectedRequest()?.RequestNumber ?? 0;
            if (Ui.Run(this, () =>
            {
                SupportRequestDB db = new SupportRequestDB();
                allRequests = IsClient ? db.GetRequestsByClient(user.ParticipantId) : db.GetRequests();
            }))
            {
                statValue0.Text = allRequests.Count(r => r.Status == SupportRequest.RequestStatus.New && r.AssignedSpecialist == null).ToString();
                statValue1.Text = allRequests.Count(r => r.Status == SupportRequest.RequestStatus.InProgress && (IsClient || r.AssignedSpecialist?.SpecialistId == user.ParticipantId)).ToString();
                statValue2.Text = allRequests.Count(r => r.Status == SupportRequest.RequestStatus.Closed && (IsClient || r.AssignedSpecialist?.SpecialistId == user.ParticipantId)).ToString();
                ApplyFilter(selected);
            }
            else
            {
                allRequests.Clear();
                statValue0.Text = statValue1.Text = statValue2.Text = "—";
                ApplyFilter();
                footerLabel.Text = "Не удалось загрузить заявки. Нажмите «Обновить».";
            }
        }

        private void ApplyFilter(int selected = 0)
        {
            if (user == null) return;
            IEnumerable<SupportRequest> items = allRequests;
            if (!IsClient)
            {
                if (section == 0)
                    items = items.Where(r => r.Status == SupportRequest.RequestStatus.New && r.AssignedSpecialist == null);
                else if (section == 1)
                    items = items.Where(r => r.AssignedSpecialist?.SpecialistId == user.ParticipantId && r.Status == SupportRequest.RequestStatus.InProgress);
                else
                    items = items.Where(r => r.AssignedSpecialist?.SpecialistId == user.ParticipantId && r.Status == SupportRequest.RequestStatus.Closed);
            }

            if (statusFilter.SelectedIndex > 0)
                items = items.Where(r => (int)r.Status == statusFilter.SelectedIndex - 1);
            if (priorityFilter.SelectedIndex > 0)
                items = items.Where(r => (int)r.Priority == priorityFilter.SelectedIndex - 1);

            string search = searchBox.Text.Trim();
            if (search.Length > 0)
                items = items.Where(r => r.RequestNumber.ToString().Contains(search) ||
                    r.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    Ui.Target(r).Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (r.Client?.FullName ?? "").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (r.AssignedSpecialist?.SpecialistName ?? "").Contains(search, StringComparison.OrdinalIgnoreCase));

            List<SupportRequest> filtered = items.OrderByDescending(r => r.RequestNumber).ToList();
            updating = true;
            try
            {
                requestsGrid.Rows.Clear();
                foreach (SupportRequest request in filtered)
                {
                    int index = requestsGrid.Rows.Add(request.RequestNumber, request.Description.Replace('\n', ' ').Replace('\r', ' '), request.RequestType,
                        Ui.Target(request), Ui.Priority(request.Priority), Ui.Status(request.Status), request.DateOfCreate,
                        IsClient ? request.AssignedSpecialist?.SpecialistName ?? "Не назначен" : request.Client?.FullName ?? "—");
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

        private void UpdateButtons()
        {
            if (user == null || updating) return;
            SupportRequest? request = SelectedRequest();
            openButton.Enabled = request != null;
            editButton.Enabled = deleteButton.Enabled = request != null && Ui.CanEdit(user, request);
            takeButton.Visible = !IsClient && section == 0;
            takeButton.Enabled = request != null && Ui.CanTake(user, request);
        }

        private void SetSection(int value)
        {
            section = value;
            Ui.SelectTab(newTabButton, section == 0);
            Ui.SelectTab(myTabButton, section == 1);
            Ui.SelectTab(historyTabButton, section == 2);
            sectionLabel.Text = section == 0 ? "Новые заявки" : section == 1 ? "Мои заявки в работе" : "История выполненных заявок";
            statusFilter.SelectedIndex = 0;
            Reload();
        }

        private void FilterChanged(object? sender, EventArgs e) { if (!updating) ApplyFilter(SelectedRequest()?.RequestNumber ?? 0); }
        private void RequestsGrid_SelectionChanged(object? sender, EventArgs e) { UpdateButtons(); }
        private void RequestsGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) OpenSelected(); }
        private void NewTabButton_Click(object? sender, EventArgs e) { SetSection(0); }
        private void MyTabButton_Click(object? sender, EventArgs e) { SetSection(1); }
        private void HistoryTabButton_Click(object? sender, EventArgs e) { SetSection(2); }
        private void RefreshButton_Click(object? sender, EventArgs e) { Reload(); }
        private void LogoutButton_Click(object? sender, EventArgs e) { Close(); }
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

        private void OpenButton_Click(object? sender, EventArgs e) { OpenSelected(); }

        private void EditButton_Click(object? sender, EventArgs e)
        {
            SupportRequest? request = SelectedRequest();
            if (request == null || !Ui.CanEdit(user, request)) return;
            using (CreateRequestForm form = new CreateRequestForm(user.ParticipantId, request.RequestNumber))
                if (form.ShowDialog(this) == DialogResult.OK) Reload();
        }

        private void DeleteButton_Click(object? sender, EventArgs e)
        {
            SupportRequest? request = SelectedRequest();
            if (request == null || !Ui.CanEdit(user, request)) return;
            if (!Ui.Confirm(this, $"Удалить новую заявку №{request.RequestNumber}?")) return;
            Ui.Run(this, () =>
            {
                SupportRequest current = Ui.GetRequest(request.RequestNumber);
                if (!Ui.CanEdit(user, current)) throw new InvalidOperationException("Можно удалить только свою новую заявку.");
                new SupportRequestDB().DeleteRequest(current.RequestNumber);
            });
            Reload();
        }

        private void TakeButton_Click(object? sender, EventArgs e)
        {
            SupportRequest? request = SelectedRequest();
            if (request == null || !Ui.CanTake(user, request)) return;
            if (Ui.Run(this, () => Ui.TakeRequest(user, request.RequestNumber)))
            {
                SetSection(1);
                footerLabel.Text = $"Заявка №{request.RequestNumber} принята в работу.";
            }
            else Reload();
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
