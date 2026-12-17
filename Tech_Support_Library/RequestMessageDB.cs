using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Tech_Support_Library
{
    public class RequestMessageDB
    {
        public event EventHandler? MessageReceived;

        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["TechSupportDB"]?.ConnectionString
            ?? throw new InvalidOperationException("Не найдена строка подключения TechSupportDB");

        private RequestMessage ReadMessage(SqlDataReader reader)
        {
            int number = reader.GetInt32(reader.GetOrdinal("RequestNumber"));
            string senderName = reader.GetString(reader.GetOrdinal("SenderName"));
            CommunicationRole role = Enum.Parse<CommunicationRole>(reader.GetString(reader.GetOrdinal("SenderRole")));
            string text = reader.GetString(reader.GetOrdinal("MessageText"));
            DateTime sentAt = reader.GetDateTime(reader.GetOrdinal("SentAt"));
            RequestMessage message = new RequestMessage(number, senderName, role, text, sentAt);

            message.ChangeMessageId(reader.GetInt32(reader.GetOrdinal("MessageId")));
            return message;
        }

        public List<RequestMessage> GetMessages(int requestNumber)
        {
            if (requestNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestNumber));

            List<RequestMessage> messages = new List<RequestMessage>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.GetMessagesByRequest", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@RequestNumber", SqlDbType.Int).Value = requestNumber;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        messages.Add(ReadMessage(reader));
                }
            }
            return messages;
        }

        public void LoadMessages(SupportRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            List<RequestMessage> messages = GetMessages(request.RequestNumber);
            request.Messages.Clear();
            request.Messages.AddRange(messages);
        }

        // Сравниваем идентификаторы уже загруженных сообщений с данными БД.
        // Старые сообщения не вызывают событие при повторной проверке таймером.
        public bool RefreshMessages(SupportRequest request, CommunicationRole recipientRole)
        {
            List<RequestMessage> messages = GetMessages(request.RequestNumber);
            HashSet<int> knownIds = new HashSet<int>();
            foreach (RequestMessage message in request.Messages)
                knownIds.Add(message.MessageId);

            bool changed = messages.Count != request.Messages.Count;
            bool received = false;
            foreach (RequestMessage message in messages)
            {
                if (!knownIds.Contains(message.MessageId))
                {
                    changed = true;
                    if (message.SenderRole != recipientRole)
                        received = true;
                }
            }

            if (!changed) return false;
            request.Messages.Clear();
            request.Messages.AddRange(messages);
            if (received)
                MessageReceived?.Invoke(this, EventArgs.Empty);
            return true;
        }

        public void InsertMessage(RequestMessage message)
        {
            if (message == null)
                throw new ArgumentNullException(nameof(message));

            if (message.MessageId != 0)
                throw new InvalidOperationException("Сообщение уже сохранено в базе");

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.InsertMessage", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@RequestNumber", SqlDbType.Int).Value = message.RequestNumber;
                command.Parameters.Add("@SenderName", SqlDbType.NVarChar, 100).Value = message.SenderName;
                command.Parameters.Add("@SenderRole", SqlDbType.NVarChar, 20).Value = message.SenderRole.ToString();
                command.Parameters.Add("@MessageText", SqlDbType.NVarChar, 1000).Value = message.MessageText;
                command.Parameters.Add("@SentAt", SqlDbType.DateTime2).Value = message.SentAt;
                connection.Open();

                int newId = Convert.ToInt32(command.ExecuteScalar());
                message.ChangeMessageId(newId);
            }
        }

        public RequestMessage SendAndSave(IRequestCommunication sender, IRequestCommunication recipient, SupportRequest request, string message)
        {
            if (sender == null)
                throw new ArgumentNullException(nameof(sender));

            if (recipient == null)
                throw new ArgumentNullException(nameof(recipient));

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            int count = request.Messages.Count;
            sender.SendMessage(recipient, request.RequestNumber, message);

            if (request.Messages.Count != count + 1)
                throw new InvalidOperationException("Получатель должен быть связан с переданной заявкой");

            RequestMessage newMessage = request.Messages[request.Messages.Count - 1];
            try
            {
                InsertMessage(newMessage);
            }
            catch
            {
                request.Messages.Remove(newMessage);
                throw;
            }
            return newMessage;
        }
    }
}
