using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech_Support_Library
{
    public class RequestResult
    {
        public string WorkDescription { get; private set; }
        public DateTime ClosedAt { get; private set; }

        public void CloseRequest(string workDescription, DateTime closedAt)
        {
            if (string.IsNullOrWhiteSpace(workDescription))
                throw new ArgumentException("Укажите результат работы");

            WorkDescription = workDescription.Trim();
            ClosedAt = closedAt;
        }


        public RequestResult(){ }
        public RequestResult(string workDescription, DateTime closedAt)
        {
            if (string.IsNullOrWhiteSpace(workDescription))
                throw new ArgumentException("Укажите результат работы");

            WorkDescription = workDescription.Trim();
            ClosedAt = closedAt;
        }

    }
}
