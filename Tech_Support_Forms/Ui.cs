using Tech_Support_Library;
using Microsoft.Data.SqlClient;
using System.Drawing;

namespace Tech_Support_Forms
{
    internal static class Ui
    {
        public static bool IsValidName(string name)
        {
            name = name.Trim();
            if (name.Length == 0 || !char.IsLetter(name[0])) return false;
            foreach (char symbol in name)
            {
                if (!char.IsLetter(symbol) && symbol != ' ' && symbol != '-' && symbol != '’' && symbol != '\'' && symbol != '.')
                    return false;
            }
            return char.IsLetter(name[name.Length - 1]) || name[name.Length - 1] == '.';
        }

        public static string Status(SupportRequest.RequestStatus status)
        {
            if (status == SupportRequest.RequestStatus.New) return "Новая";
            if (status == SupportRequest.RequestStatus.InProgress) return "В работе";
            if (status == SupportRequest.RequestStatus.Closed) return "Закрыта";
            return status.ToString();
        }

        public static string Priority(SupportRequest.RequestPriority priority)
        {
            if (priority == SupportRequest.RequestPriority.Low) return "Низкий";
            if (priority == SupportRequest.RequestPriority.Medium) return "Средний";
            if (priority == SupportRequest.RequestPriority.High) return "Высокий";
            return priority.ToString();
        }

        public static string Target(SupportRequest request)
        {
            if (request is EquipmentRequest equipment)
                return $"{equipment.Device.Name} (№{equipment.Device.InventoryNumber})";
            if (request is SoftwareRequest software)
                return software.SoftwareName;
            return "";
        }

        public static string ErrorText(Exception ex)
        {
            if (ex is SqlException sql)
            {
                if (sql.Number == 547)
                    return "Операция невозможна: запись связана с другими данными. Проверьте связанные заявки и справочники.";
                if (sql.Number == 2601 || sql.Number == 2627)
                    return "Такая запись уже существует. Проверьте введённые данные.";
            }
            return ex.Message;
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
            SupportRequest? request = new SupportRequestDB().GetRequest(number);
            if (request == null) throw new InvalidOperationException("Заявка больше не существует. Обновите список.");
            return request;
        }

        public static bool CanTake(IRequestCommunication user, SupportRequest request)
        {
            return user.Role == CommunicationRole.Specialist && request.Status == SupportRequest.RequestStatus.New && request.AssignedSpecialist == null;
        }

        public static bool CanWork(IRequestCommunication user, SupportRequest request)
        {
            return user.Role == CommunicationRole.Specialist && request.Status == SupportRequest.RequestStatus.InProgress && request.AssignedSpecialist?.SpecialistId == user.ParticipantId;
        }

        public static void TakeRequest(IRequestCommunication user, int number)
        {
            SupportRequest request = GetRequest(number);
            if (!CanTake(user, request))
                throw new InvalidOperationException("Эта заявка уже принята или недоступна.");
            SupportSpecialist? specialist = new SupportSpecialistDB().GetSpecialist(user.ParticipantId);
            if (specialist == null) throw new InvalidOperationException("Специалист не найден в справочнике.");
            request.AssignedSpecialist = specialist;
            request.ChangeStatus(SupportRequest.RequestStatus.InProgress);
            new SupportRequestDB().UpdateRequest(request);
        }
    }
}
