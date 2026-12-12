using Tech_Support_Library;
using Microsoft.Data.SqlClient;
using System.Drawing;

namespace Tech_Support_Forms
{
    internal static class Ui
    {
        public static string Status(SupportRequest.RequestStatus status)
        {
            return status switch
            {
                SupportRequest.RequestStatus.New => "Новая",
                SupportRequest.RequestStatus.InProgress => "В работе",
                SupportRequest.RequestStatus.Closed => "Закрыта",
                _ => status.ToString()
            };
        }

        public static string Priority(SupportRequest.RequestPriority priority)
        {
            return priority switch
            {
                SupportRequest.RequestPriority.Low => "Низкий",
                SupportRequest.RequestPriority.Medium => "Средний",
                SupportRequest.RequestPriority.High => "Высокий",
                _ => priority.ToString()
            };
        }

        public static string ActionName(SoftwareRequest.SoftwareAction action)
        {
            return action switch
            {
                SoftwareRequest.SoftwareAction.Installation => "Установка",
                SoftwareRequest.SoftwareAction.Configuration => "Настройка",
                SoftwareRequest.SoftwareAction.Troubleshooting => "Устранение ошибки",
                _ => action.ToString()
            };
        }

        public static string Target(SupportRequest request)
        {
            if (request is EquipmentRequest equipment)
                return $"{equipment.Device.Name} (№{equipment.Device.InventoryNumber})";
            if (request is SoftwareRequest software)
                return software.SoftwareName;
            return "";
        }

        public static bool Run(Form owner, Action action)
        {
            try
            {
                owner.UseWaitCursor = true;
                action();
                return true;
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                if (ex is SqlException sql && sql.Number == 547)
                    message = "Операция невозможна: запись связана с другими данными. Проверьте связанные заявки и справочники.";
                else if (ex is SqlException duplicate && (duplicate.Number == 2601 || duplicate.Number == 2627))
                    message = "Такая запись уже существует. Проверьте введённые данные.";
                MessageBox.Show(owner, message, "Не удалось выполнить действие", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            finally
            {
                owner.UseWaitCursor = false;
            }
        }

        public static void Notice(Form owner, string message)
        {
            MessageBox.Show(owner, message, "Техническая поддержка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(Form owner, string message)
        {
            return MessageBox.Show(owner, message, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        public static void SelectTab(Button button, bool selected)
        {
            button.BackColor = selected ? Color.FromArgb(36, 89, 166) : Color.White;
            button.ForeColor = selected ? Color.White : Color.FromArgb(29, 44, 65);
        }

        public static void AddColumn(DataGridView grid, string name, string header, float width, int minWidth = 65)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name, HeaderText = header, FillWeight = width, MinimumWidth = minWidth,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
        }

        public static SupportRequest GetRequest(int number)
        {
            return new SupportRequestDB().GetRequest(number) ?? throw new InvalidOperationException("Заявка больше не существует. Обновите список.");
        }

        public static bool CanView(IRequestCommunication user, SupportRequest request)
        {
            if (user.Role == CommunicationRole.Client)
                return request.Client?.ClientId == user.ParticipantId;
            return request.AssignedSpecialist?.SpecialistId == user.ParticipantId ||
                (request.Status == SupportRequest.RequestStatus.New && request.AssignedSpecialist == null);
        }

        public static bool CanEdit(IRequestCommunication user, SupportRequest request)
        {
            return user.Role == CommunicationRole.Client && request.Client?.ClientId == user.ParticipantId &&
                request.Status == SupportRequest.RequestStatus.New && request.AssignedSpecialist == null;
        }

        public static bool CanTake(IRequestCommunication user, SupportRequest request)
        {
            return user.Role == CommunicationRole.Specialist && request.Status == SupportRequest.RequestStatus.New && request.AssignedSpecialist == null;
        }

        public static bool CanWork(IRequestCommunication user, SupportRequest request)
        {
            return user.Role == CommunicationRole.Specialist && request.Status == SupportRequest.RequestStatus.InProgress &&
                request.AssignedSpecialist?.SpecialistId == user.ParticipantId;
        }

        public static void TakeRequest(IRequestCommunication user, int number)
        {
            SupportRequest request = GetRequest(number);
            if (!CanTake(user, request))
                throw new InvalidOperationException("Эта заявка уже принята или недоступна.");
            SupportSpecialist specialist = new SupportSpecialistDB().GetSpecialist(user.ParticipantId)
                ?? throw new InvalidOperationException("Специалист не найден в справочнике.");
            specialist.TakeRequest(request);
            new SupportRequestDB().UpdateRequest(request);
        }
    }
}
