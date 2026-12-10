using System;

namespace Tech_Support_Library
{
    public class RequestMessage
    {
        public int MessageId { get; private set; }
        public int RequestNumber { get; }
        public string SenderName { get; }
        public CommunicationRole SenderRole { get; }
        public string MessageText { get; }
        public DateTime SentAt { get; }

        internal void ChangeMessageId(int newId)
        {
            if (newId <= 0)
                throw new ArgumentOutOfRangeException(nameof(newId));

            if (MessageId != 0)
                throw new InvalidOperationException("Номер сообщения уже установлен");

            MessageId = newId;
        }

        internal RequestMessage(int requestNumber, string senderName, CommunicationRole senderRole, string messageText, DateTime sentAt)
        {
            if (requestNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestNumber));

            if (string.IsNullOrWhiteSpace(senderName))
                throw new ArgumentException("Не указан отправитель", nameof(senderName));

            if (!Enum.IsDefined(senderRole))
                throw new ArgumentOutOfRangeException(nameof(senderRole));

            if (string.IsNullOrWhiteSpace(messageText))
                throw new ArgumentException("Сообщение не может быть пустым", nameof(messageText));

            if (messageText.Trim().Length > 1000)
                throw new ArgumentException("Сообщение не может содержать более 1000 символов", nameof(messageText));

            RequestNumber = requestNumber;
            SenderName = senderName.Trim();
            SenderRole = senderRole;
            MessageText = messageText.Trim();
            SentAt = sentAt;
        }
    }
}
