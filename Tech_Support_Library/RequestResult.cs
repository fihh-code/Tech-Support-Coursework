using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech_Support_Library
{
    public class RequestResult
    {
        private string workDescription = "";
        public string WorkDescription
        {
            get { return workDescription; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Укажите результат работы");
                workDescription = value.Trim();
            }
        }

        public DateTime ClosedAt { get; set; }
        internal RequestResult() { }
    }
}
