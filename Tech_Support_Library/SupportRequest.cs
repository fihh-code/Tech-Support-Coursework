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
        public RequestStatus Status { get; internal set; } = RequestStatus.New;
        public void ChangeStatus(RequestStatus newStatus)
        {
            if (Status == newStatus) return;
            if (Status == RequestStatus.Closed) throw new InvalidOperationException("Закрытую заявку нельзя изменить");
            if (newStatus == RequestStatus.InProgress && (Status != RequestStatus.New || AssignedSpecialist == null))
                throw new InvalidOperationException("Для принятия новой заявки укажите специалиста");
            if (newStatus == RequestStatus.Closed && (Status != RequestStatus.InProgress || string.IsNullOrWhiteSpace(Result.WorkDescription) || Result.ClosedAt == default))
                throw new InvalidOperationException("Закрыть можно только заявку в работе с заполненным результатом");

            RequestStatus oldStatus = Status;
            Status = newStatus;
            StatusChanged?.Invoke(this, new RequestStatusChangedEventArgs(RequestNumber, oldStatus, newStatus));
        }

        public List<RequestMessage> Messages { get; } = new List<RequestMessage>();

        // Композиция: результат создаётся самой заявкой и не может быть заменён.
        public RequestResult Result { get; }

        private SupportSpecialist? assignedSpecialist;
        public SupportSpecialist? AssignedSpecialist
        {
            get { return assignedSpecialist; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value));
                if (assignedSpecialist != null || Status != RequestStatus.New)
                    throw new InvalidOperationException("Можно назначить специалиста только новой заявке");
                assignedSpecialist = value;
                value.AssignedRequests.Add(this);
            }
        }

        private Client? client;
        public Client? Client
        {
            get { return client; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value));
                if (client != null)
                    throw new InvalidOperationException("У заявки уже есть клиент");
                client = value;
                value.Requests.Add(this);
            }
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

    }
}
