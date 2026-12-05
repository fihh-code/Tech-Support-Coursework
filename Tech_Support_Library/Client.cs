using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech_Support_Library
{
    public class Client
    {
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public List<SupportRequest> Requests { get; private set; } = new List<SupportRequest>();

        public int ClientId { get; private set; }
        internal void ChangeClientId(int newId)
        {
            if (newId <= 0)
                throw new ArgumentOutOfRangeException(nameof(newId));

            if (ClientId != 0)
                throw new InvalidOperationException("Номер клиента уже установлен");

            ClientId = newId;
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
