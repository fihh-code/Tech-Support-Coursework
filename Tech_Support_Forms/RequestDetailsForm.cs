using Tech_Support_Library;
using System.Drawing;

namespace Tech_Support_Forms
{
    public partial class RequestDetailsForm : Form
    {
        private IRequestCommunication user = null!;
        private int requestNumber;
        private SupportRequest? current;

        public RequestDetailsForm()
        {
            InitializeComponent();
            closeButton.DialogResult = DialogResult.Cancel;
            priorityBox.Items.AddRange(new object[] { "Низкий", "Средний", "Высокий" });
            priorityBox.SelectedIndex = 1;
            messageBox.TextChanged += (s, e) => UpdateActions();
        }

        public RequestDetailsForm(IRequestCommunication user, int requestNumber) : this()
        {
            this.user = user;
            this.requestNumber = requestNumber;
            titleLabel.Text = $"Заявка №{requestNumber}";
            Shown += (s, e) => Reload();
        }

        private SupportRequest ReadAvailableRequest()
        {
            SupportRequest request = Ui.GetRequest(requestNumber);
            if (!Ui.CanView(user, request)) throw new InvalidOperationException("Заявка больше недоступна для просмотра.");
            return request;
        }

        private void Reload()
        {
            if (user == null) return;
            SupportRequest? request = null;
            if (!Ui.Run(this, () =>
            {
                request = ReadAvailableRequest();
                // Переписка загружается в тот же объект заявки, который связан с обоими участниками.
                new RequestMessageDB().LoadMessages(request);
            }))
            {
                current = null;
                metaLabel.Text = "Не удалось загрузить заявку. Нажмите «Обновить».";
                statusLabel.Text = "Недоступна";
                descriptionBox.Clear();
                resultBox.Clear();
                chatBox.Clear();
                UpdateActions();
                return;
            }
            current = request!;
            statusLabel.Text = Ui.Status(current.Status);
            statusLabel.ForeColor = current.Status == SupportRequest.RequestStatus.Closed ? Color.FromArgb(24, 110, 70) : Color.FromArgb(36, 89, 166);
            string target = current is EquipmentRequest equipment
                ? $"Оборудование: {Ui.Target(current)}\r\nРасположение: {equipment.Device.Location}"
                : current is SoftwareRequest software ? $"Программа: {software.SoftwareName}\r\nДействие: {Ui.ActionName(software.Action)}" : Ui.Target(current);
            metaLabel.Text = $"Тип: {current.RequestType}\r\n{target}\r\nПриоритет: {Ui.Priority(current.Priority)}\r\nСоздана: {current.DateOfCreate:dd.MM.yyyy HH:mm}\r\nЗаявитель: {current.Client?.FullName}\r\nСпециалист: {current.AssignedSpecialist?.SpecialistName ?? "Не назначен"}";
            descriptionBox.Text = current.Description;
            resultBox.Text = current.Status == SupportRequest.RequestStatus.Closed
                ? $"Завершена: {current.Result.ClosedAt:dd.MM.yyyy HH:mm}\r\n{current.Result.WorkDescription}"
                : "Результат появится после завершения заявки.";
            priorityBox.SelectedIndex = (int)current.Priority;
            RenderChat(current);
            UpdateActions();
        }

        private void RenderChat(SupportRequest request)
        {
            chatBox.Clear();
            if (request.Messages.Count == 0)
            {
                chatBox.SelectionColor = Color.FromArgb(89, 104, 123);
                chatBox.AppendText("Сообщений пока нет.");
            }
            else
            {
                foreach (RequestMessage message in request.Messages)
                {
                    bool own = message.SenderRole == user.Role;
                    chatBox.SelectionAlignment = own ? HorizontalAlignment.Right : HorizontalAlignment.Left;
                    chatBox.SelectionColor = own ? Color.FromArgb(36, 89, 166) : Color.FromArgb(89, 104, 123);
                    chatBox.AppendText($"{message.SenderName} · {message.SentAt:dd.MM HH:mm}\n");
                    chatBox.SelectionAlignment = own ? HorizontalAlignment.Right : HorizontalAlignment.Left;
                    chatBox.SelectionColor = Color.FromArgb(29, 44, 65);
                    chatBox.AppendText(message.MessageText + "\n\n");
                }
            }
            chatBox.SelectionStart = chatBox.TextLength;
            chatBox.ScrollToCaret();
        }

        private void UpdateActions()
        {
            bool take = user != null && current != null && Ui.CanTake(user, current);
            bool work = user != null && current != null && Ui.CanWork(user, current);
            bool chat = current != null && current.Status == SupportRequest.RequestStatus.InProgress && current.AssignedSpecialist != null && user != null && Ui.CanView(user, current);
            takeButton.Visible = take;
            priorityBox.Visible = priorityButton.Visible = finishButton.Visible = work;
            messageBox.Enabled = chat;
            sendButton.Enabled = chat && !string.IsNullOrWhiteSpace(messageBox.Text);
            chatHint.Text = current == null ? "Переписка недоступна." : current.Status == SupportRequest.RequestStatus.New
                ? "Переписка откроется после принятия заявки." : current.Status == SupportRequest.RequestStatus.Closed
                ? "Заявка закрыта. История доступна для чтения." : "Для получения новых сообщений нажмите «Обновить».";
        }

        private void RefreshButton_Click(object? sender, EventArgs e) { Reload(); }

        private void SendButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(messageBox.Text)) return;
            if (Ui.Run(this, () =>
            {
                SupportRequest request = ReadAvailableRequest();
                Client client = request.Client ?? throw new InvalidOperationException("Клиент не найден.");
                SupportSpecialist specialist = request.AssignedSpecialist ?? throw new InvalidOperationException("Специалист ещё не назначен.");
                if (request.Status != SupportRequest.RequestStatus.InProgress)
                    throw new InvalidOperationException("Переписка доступна только по заявкам в работе.");
                RequestMessageDB db = new RequestMessageDB();
                db.LoadMessages(request);
                // Используются восстановленные участники одной заявки, а не отдельные объекты из формы входа.
                if (user.Role == CommunicationRole.Client)
                    db.SendAndSave(client, specialist, request, messageBox.Text);
                else
                    db.SendAndSave(specialist, client, request, messageBox.Text);
            })) messageBox.Clear();
            Reload();
        }

        private void TakeButton_Click(object? sender, EventArgs e)
        {
            if (Ui.Run(this, () => Ui.TakeRequest(user, requestNumber)))
                Ui.Notice(this, "Заявка принята в работу.");
            Reload();
        }

        private void PriorityButton_Click(object? sender, EventArgs e)
        {
            if (priorityBox.SelectedIndex < 0) return;
            if (Ui.Run(this, () =>
            {
                SupportRequest request = ReadAvailableRequest();
                if (!Ui.CanWork(user, request)) throw new InvalidOperationException("Изменять приоритет может только назначенный специалист.");
                request.PriorityChange((SupportRequest.RequestPriority)priorityBox.SelectedIndex);
                new SupportRequestDB().UpdateRequest(request);
            })) Ui.Notice(this, "Приоритет сохранён.");
            Reload();
        }

        private void FinishButton_Click(object? sender, EventArgs e)
        {
            if (current == null || !Ui.CanWork(user, current)) return;
            using (CloseRequestForm form = new CloseRequestForm(requestNumber))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                string notice = "Заявка завершена.";
                if (Ui.Run(this, () =>
                {
                    SupportRequest request = ReadAvailableRequest();
                    if (!Ui.CanWork(user, request)) throw new InvalidOperationException("Заявку может завершить только назначенный специалист.");
                    request.StatusChanged += (s, args) => notice = $"Статус заявки №{args.RequestNumber} изменён: {Ui.Status(args.NewStatus)}.";
                    request.CloseRequest(form.WorkDescription);
                    new SupportRequestDB().UpdateRequest(request);
                })) Ui.Notice(this, notice);
            }
            Reload();
        }
    }
}
