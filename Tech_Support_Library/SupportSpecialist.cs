using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech_Support_Library
{
    public class SupportSpecialist : IRequestCommunication
    {
        public string SpecialistName { get; private set; }
        public string SpecialistEmail { get; private set; }
        public List<SupportRequest> AssignedRequests { get; private set; } = new List<SupportRequest>();
        public int SpecialistId { get; private set; }
        public string ParticipantName { get { return SpecialistName; } }
        public int ParticipantId { get { return SpecialistId; } }
        public CommunicationRole Role { get { return CommunicationRole.Specialist; } }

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

            SupportRequest? request = AssignedRequests.Find(r => r.RequestNumber == requestNumber);
            if (request == null || request.AssignedSpecialist?.SpecialistId != SpecialistId || SpecialistId <= 0)
                throw new InvalidOperationException("Заявка не назначена специалисту");

            if (sender.Role != CommunicationRole.Client || sender.ParticipantId <= 0 ||
                request.Client?.ClientId != sender.ParticipantId)
                throw new InvalidOperationException("Отправитель не является клиентом этой заявки");

            if (request.Status != SupportRequest.RequestStatus.InProgress)
                throw new InvalidOperationException("Переписка доступна только по заявкам в работе");

            request.AddMessage(new RequestMessage(requestNumber, sender.ParticipantName, sender.Role, message, DateTime.Now));
        }

        internal void ChangeSpecialistId(int newId)
        {
            if (newId <= 0)
                throw new ArgumentOutOfRangeException(nameof(newId));

            if (SpecialistId != 0)
                throw new InvalidOperationException("Номер специалиста уже установлен");

            SpecialistId = newId;
        }

        public void TakeRequest(SupportRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            request.AssignSpecialist(this);
            AssignedRequests.Add(request);
            request.ChangeStatus(SupportRequest.RequestStatus.InProgress);
        }

        public void ChangeInfo(string fullName, string email)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Имя и почта не могут быть пустыми");

            SpecialistName = fullName.Trim();
            SpecialistEmail = email.Trim();
        }

        public SupportSpecialist(string fullName, string email)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Имя и почта не могут быть пустыми");
            }

            SpecialistName = fullName.Trim();
            SpecialistEmail = email.Trim();
        }
    }
}

