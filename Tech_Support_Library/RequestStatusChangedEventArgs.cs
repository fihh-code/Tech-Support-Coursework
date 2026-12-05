using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tech_Support_Library
{
    public class RequestStatusChangedEventArgs : EventArgs
    {
        public int RequestNumber { get; }
        public SupportRequest.RequestStatus OldStatus { get; }
        public SupportRequest.RequestStatus NewStatus { get; }

        public RequestStatusChangedEventArgs(int requestNumber, SupportRequest.RequestStatus oldStatus, SupportRequest.RequestStatus newStatus)
        {
            RequestNumber = requestNumber;
            OldStatus = oldStatus;
            NewStatus = newStatus;
        }
    }
}