using System.Runtime.InteropServices.Swift;

namespace Tech_Support_Library
{
    public abstract class SupportRequest
    {
        public event EventHandler<RequestStatusChangedEventArgs>? StatusChanged;

        public int RequestNumber { get; private set; }
        internal void ChangeRequestNumber(int newNumber)
        {
            if (newNumber <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(newNumber), "Некорректный номер заявки");
            }

            if (RequestNumber != 0)
            {
                throw new InvalidOperationException("Номер заявки уже присвоен");
            }

            RequestNumber = newNumber;
        }

        private string description = "";
        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Описание не может быть пустым", nameof(Description));
                }

                description = value.Trim();
            }
        }
        public enum RequestPriority {Low, Medium, High}
        public RequestPriority Priority { get; private set; }
        public void PriorityChange(RequestPriority newPriority)
        {
            Priority = newPriority;
        }


        public enum RequestStatus { New, InProgress, Closed}
        public RequestStatus Status { get; private set; } = RequestStatus.New;
        public void ChangeStatus(RequestStatus newStatus)
        {
            if (Status == newStatus) return;
            if (Status == RequestStatus.Closed) throw new InvalidOperationException("Закрытую заявку нельзя изменить");
            if (newStatus == RequestStatus.Closed && string.IsNullOrWhiteSpace(Result.WorkDescription)) throw new InvalidOperationException("Укажите результат работы");

            RequestStatus oldStatus = Status;
            Status = newStatus;
            StatusChanged?.Invoke(this, new RequestStatusChangedEventArgs(RequestNumber, oldStatus, newStatus));
        }

        public List<RequestMessage> Messages { get; private set; } = new List<RequestMessage>();

        internal void AddMessage(RequestMessage message)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));

            if (message.RequestNumber != RequestNumber)
                throw new InvalidOperationException("Сообщение относится к другой заявке");

            Messages.Add(message);
        }

        internal void RestoreMessages(List<RequestMessage> messages)
        {
            if (messages == null)
                throw new ArgumentNullException(nameof(messages));

            if (messages.Exists(m => m.RequestNumber != RequestNumber))
                throw new InvalidOperationException("Среди сообщений есть записи от другой заявки");

            Messages.Clear();
            foreach (RequestMessage message in messages)
                AddMessage(message);
        }

        public RequestResult Result { get; }
        public void CloseRequest(string workDescription)
        {
            if (Status != RequestStatus.InProgress)
                throw new InvalidOperationException("Закрыть можно только заявку в работе");

            Result.CloseRequest(workDescription, DateTime.Now);
            ChangeStatus(RequestStatus.Closed);
        }

        public SupportSpecialist? AssignedSpecialist { get; private set; }
        internal void AssignSpecialist(SupportSpecialist specialist)
        {
            if (specialist == null)
                throw new ArgumentNullException(nameof(specialist));

            if (AssignedSpecialist != null)
                throw new InvalidOperationException("Заявка уже назначена специалисту");

            if (Status != RequestStatus.New)
                throw new InvalidOperationException("Можно принять только новую заявку");

            AssignedSpecialist = specialist;
        }

        public Client? Client { get; private set; }
        public void AssignClient(Client client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            if (Client != null)
                throw new InvalidOperationException("У заявки уже есть клиент");

            Client = client;
            client.Requests.Add(this);
        }

        public DateTime DateOfCreate { get; private set; }
        public void ChangeDateOfCreate(DateTime newTime)
        {
            DateOfCreate = newTime;
        }

        public abstract string RequestType {get;}

        public virtual string GetInfo()
        {
            return $"Заявка №{RequestNumber}, тип: {RequestType}, описание: {Description}, приоритет: {Priority}, статус: {Status}, дата создания: {DateOfCreate:g}";
        }
        public string GetInfo(bool shortVersion)
        {
            if (shortVersion)
            {
                return $"Заявка №{RequestNumber}, тип: {RequestType}, статус: {Status}";
            }

            return GetInfo();
        }

        internal void RestoreValues(Client client, SupportSpecialist? specialist, string? workDescription, DateTime? closedAt)
        {
            Client = client ?? throw new ArgumentNullException(nameof(client));
            client.Requests.Add(this);

            AssignedSpecialist = specialist;

            if (specialist != null)
                specialist.AssignedRequests.Add(this);

            if (Status == RequestStatus.Closed)
            {
                if (string.IsNullOrWhiteSpace(workDescription) || !closedAt.HasValue)
                    throw new InvalidOperationException("У закрытой заявки отсутствует результат работы");

                Result.CloseRequest(workDescription, closedAt.Value);
            }
        }



        protected SupportRequest(string description, RequestPriority priority)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Описание не может быть пустым", nameof(description));
            }

            Result = new RequestResult();
            Description = description.Trim();
            Priority = priority;
            DateOfCreate = DateTime.Now;
        }

        protected SupportRequest(int number, string description, RequestPriority priority, RequestStatus status, DateTime dateOfCreate) : this(description, priority)
        {
            if (number <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Некорректный номер заявки");
            }

            RequestNumber = number;
            Status = status;
            DateOfCreate = dateOfCreate;
        }
    }
}
