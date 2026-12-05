using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech_Support_Library
{
    public class SupportSpecialist
    {
        public string SpecialistName { get; private set; }
        public string SpecialistEmail { get; private set; }
        public List<SupportRequest> AssignedRequests { get; private set; } = new List<SupportRequest>();
        public int SpecialistId { get; private set; }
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

