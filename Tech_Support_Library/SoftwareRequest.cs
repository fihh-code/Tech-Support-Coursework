using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech_Support_Library
{
    public class SoftwareRequest : SupportRequest
    {
        public string SoftwareName { get; private set; }

        public enum SoftwareAction { Installation, Configuration, Troubleshooting }
        public SoftwareAction Action { get; private set; }

        public override string RequestType
        {
            get { return "Программное обеспечение"; }
        }
        public override string GetInfo()
        {
            return base.GetInfo() + $", программа: {SoftwareName}, требуется: {Action}";
        }

        public SoftwareRequest(string description, RequestPriority priority, string softwareName, SoftwareAction action) : base(description, priority)
        {
            if (string.IsNullOrWhiteSpace(softwareName))
            {
                throw new ArgumentException("Название программы не может быть пустым", nameof(softwareName));
            }

            SoftwareName = softwareName.Trim();
            Action = action;
        }
        internal SoftwareRequest(int number,string description,RequestPriority priority,RequestStatus status,DateTime dateOfCreate,string softwareName,SoftwareAction action): base(number, description, priority, status, dateOfCreate)
        {
            if (string.IsNullOrWhiteSpace(softwareName))
                throw new ArgumentException("Укажите название программы");

            SoftwareName = softwareName.Trim();
            Action = action;
        }
    }
}
