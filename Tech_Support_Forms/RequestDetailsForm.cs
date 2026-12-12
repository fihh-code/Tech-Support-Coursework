using Tech_Support_Library;
using System.Drawing;

namespace Tech_Support_Forms
{
    public partial class RequestDetailsForm : Form
    {
        private IRequestCommunication user = null!;
        private int requestNumber;
        private SupportRequest? current;
        private string statusNotice = "Заявка завершена.";

        public RequestDetailsForm()
        {
            InitializeComponent();
            closeButton.DialogResult = DialogResult.Cancel;
            priorityBox.Items.AddRange(new object[] { "Низкий", "Средний", "Высокий" });
            priorityBox.SelectedIndex = 1;
            messageBox.TextChanged += MessageBox_TextChanged;
        }

        public RequestDetailsForm(IRequestCommunication user, int requestNumber) : this()
        {
            this.user = user;
            this.requestNumber = requestNumber;
            titleLabel.Text = $"Заявка №{requestNumber}";
            Shown += Form_Shown;
        }

        private void Form_Shown(object? sender, EventArgs e)
        {
            Reload();
        }

        private void MessageBox_TextChanged(object? sender, EventArgs e)
        {
            UpdateActions();
        }

        private bool CanView(SupportRequest request)
        {
            if (user.Role == CommunicationRole.Client)
                return request.Client?.ClientId == user.ParticipantId;
            return request.AssignedSpecialist?.SpecialistId == user.ParticipantId || (request.Status == SupportRequest.RequestStatus.New && request.AssignedSpecialist == null);
        }

        private SupportRequest ReadAvailableRequest()
        {
            SupportRequest request = Ui.GetRequest(requestNumber);
            if (!CanView(request)) throw new InvalidOperationException("Заявка больше недоступна для просмотра.");
            return request;
        }

        private void Reload()
        {
            if (user == null) return;
            SupportRequest request;
            try
            {
                UseWaitCursor = true;
                request = ReadAvailableRequest();
                // Переписка загружается в тот же объект заявки, который связан с обоими участниками.
                new RequestMessageDB().LoadMessages(request);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                current = null;
                metaLabel.Text = "Не удалось загрузить заявку. Нажмите «Обновить».";
                statusLabel.Text = "Недоступна";
                descriptionBox.Clear();
                resultBox.Clear();
                chatBox.Clear();
                UpdateActions();
                return;
            }
            finally { UseWaitCursor = false; }
            current = request;
            statusLabel.Text = Ui.Status(current.Status);
            statusLabel.ForeColor = current.Status == SupportRequest.RequestStatus.Closed ? Color.FromArgb(24, 110, 70) : Color.FromArgb(36, 89, 166);
            string target = Ui.Target(current);
            if (current is EquipmentRequest equipment)
                target = $"Оборудование: {target}\r\nРасположение: {equipment.Device.Location}";
            else if (current is SoftwareRequest software)
            {
                string action = software.Action.ToString();
                if (software.Action == SoftwareRequest.SoftwareAction.Installation) action = "Установка";
                else if (software.Action == SoftwareRequest.SoftwareAction.Configuration) action = "Настройка";
                else if (software.Action == SoftwareRequest.SoftwareAction.Troubleshooting) action = "Устранение ошибки";
                target = $"Программа: {software.SoftwareName}\r\nДействие: {action}";
            }
            metaLabel.Text = $"Тип: {current.RequestType}\r\n{target}\r\nПриоритет: {Ui.Priority(current.Priority)}\r\nСоздана: {current.DateOfCreate:dd.MM.yyyy HH:mm}\r\nЗаявитель: {current.Client?.FullName}\r\nСпециалист: {current.AssignedSpecialist?.SpecialistName ?? "Не назначен"}";
            descriptionBox.Text = current.Description;
            if (current.Status == SupportRequest.RequestStatus.Closed)
                resultBox.Text = $"Завершена: {current.Result.ClosedAt:dd.MM.yyyy HH:mm}\r\n{current.Result.WorkDescription}";
            else
                resultBox.Text = "Результат появится после завершения заявки.";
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
            bool chat = current != null && current.Status == SupportRequest.RequestStatus.InProgress && current.AssignedSpecialist != null && user != null && CanView(current);
            takeButton.Visible = take;
            priorityBox.Visible = priorityButton.Visible = finishButton.Visible = work;
            messageBox.Enabled = chat;
            sendButton.Enabled = chat && !string.IsNullOrWhiteSpace(messageBox.Text);
            if (current == null) chatHint.Text = "Переписка недоступна.";
            else if (current.Status == SupportRequest.RequestStatus.New) chatHint.Text = "Переписка откроется после принятия заявки.";
            else if (current.Status == SupportRequest.RequestStatus.Closed) chatHint.Text = "Заявка закрыта. История доступна для чтения.";
            else chatHint.Text = "Для получения новых сообщений нажмите «Обновить».";
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            Reload();
        }

        private void SendButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(messageBox.Text)) return;
            try
            {
                UseWaitCursor = true;
                SupportRequest request = ReadAvailableRequest();
                Client? client = request.Client;
                SupportSpecialist? specialist = request.AssignedSpecialist;
                if (client == null) throw new InvalidOperationException("Клиент не найден.");
                if (specialist == null) throw new InvalidOperationException("Специалист ещё не назначен.");
                if (request.Status != SupportRequest.RequestStatus.InProgress)
                    throw new InvalidOperationException("Переписка доступна только по заявкам в работе.");
                RequestMessageDB db = new RequestMessageDB();
                db.LoadMessages(request);
                // Используются восстановленные участники одной заявки, а не отдельные объекты из формы входа.
                if (user.Role == CommunicationRole.Client)
                    db.SendAndSave(client, specialist, request, messageBox.Text);
                else
                    db.SendAndSave(specialist, client, request, messageBox.Text);
                messageBox.Clear();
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
            try
            {
                UseWaitCursor = true;
                Ui.TakeRequest(user, requestNumber);
                MessageBox.Show(this, "Заявка принята в работу.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { UseWaitCursor = false; }
            Reload();
        }

        private void PriorityButton_Click(object? sender, EventArgs e)
        {
            if (priorityBox.SelectedIndex < 0) return;
            try
            {
                UseWaitCursor = true;
                SupportRequest request = ReadAvailableRequest();
                if (!Ui.CanWork(user, request)) throw new InvalidOperationException("Изменять приоритет может только назначенный специалист.");
                request.PriorityChange((SupportRequest.RequestPriority)priorityBox.SelectedIndex);
                new SupportRequestDB().UpdateRequest(request);
                MessageBox.Show(this, "Приоритет сохранён.", "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { UseWaitCursor = false; }
            Reload();
        }

        private void Request_StatusChanged(object? sender, RequestStatusChangedEventArgs args)
        {
            statusNotice = $"Статус заявки №{args.RequestNumber} изменён: {Ui.Status(args.NewStatus)}.";
        }

        private void FinishButton_Click(object? sender, EventArgs e)
        {
            if (current == null || !Ui.CanWork(user, current)) return;
            using (CloseRequestForm form = new CloseRequestForm(requestNumber))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                statusNotice = "Заявка завершена.";
                try
                {
                    UseWaitCursor = true;
                    SupportRequest request = ReadAvailableRequest();
                    if (!Ui.CanWork(user, request)) throw new InvalidOperationException("Заявку может завершить только назначенный специалист.");
                    request.StatusChanged += Request_StatusChanged;
                    request.CloseRequest(form.WorkDescription);
                    request.StatusChanged -= Request_StatusChanged;
                    new SupportRequestDB().UpdateRequest(request);
                    MessageBox.Show(this, statusNotice, "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, Ui.ErrorText(ex), "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally { UseWaitCursor = false; }
            }
            Reload();
        }
    }
}
