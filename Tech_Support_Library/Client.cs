using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech_Support_Library
{
    public class Client : IRequestCommunication
    {
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public List<SupportRequest> Requests { get; private set; } = new List<SupportRequest>();
        public string ParticipantName { get { return FullName; } }
        public int ParticipantId { get { return ClientId; } }
        public CommunicationRole Role { get { return CommunicationRole.Client; } }

        public void SendMessage(IRequestCommunication recipient, int requestNumber, string message)
        {
            if (recipient == null)
                throw new ArgumentNullException(nameof(recipient));

            if (requestNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestNumber));

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Сообщение не может быть пустым", nameof(message));

            recipient.ReceiveMessage(this, requestNumber, message);
        }

        public void ReceiveMessage(IRequestCommunication sender, int requestNumber, string message)
        {
            if (sender == null)
                throw new ArgumentNullException(nameof(sender));

            if (requestNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestNumber));

            SupportRequest? request = Requests.Find(r => r.RequestNumber == requestNumber);
            if (request == null || request.Client?.ClientId != ClientId || ClientId <= 0)
                throw new InvalidOperationException("Заявка не принадлежит клиенту");

            if (sender.Role != CommunicationRole.Specialist || sender.ParticipantId <= 0 ||
                request.AssignedSpecialist?.SpecialistId != sender.ParticipantId)
                throw new InvalidOperationException("Отправитель не является назначенным специалистом");

            if (request.Status != SupportRequest.RequestStatus.InProgress)
                throw new InvalidOperationException("Переписка доступна только по заявкам в работе");

            request.Messages.Add(new RequestMessage(requestNumber, sender.ParticipantName, sender.Role, message, DateTime.Now));
        }


        public int ClientId { get; private set; }
        internal void ChangeClientId(int newId)
        {
            if (newId <= 0)
                throw new ArgumentOutOfRangeException(nameof(newId));

            if (ClientId != 0)
                throw new InvalidOperationException("Номер клиента уже установлен");

            ClientId = newId;
        }

        public void ChangeInfo(string fullName, string email)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Имя и почта не могут быть пустыми");

            FullName = fullName.Trim();
            Email = email.Trim();
        }

        public Client(string fullName, string email)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Имя и почта не могут быть пустыми");
            }

            FullName = fullName.Trim();
            Email = email.Trim();
        }
    }
}
