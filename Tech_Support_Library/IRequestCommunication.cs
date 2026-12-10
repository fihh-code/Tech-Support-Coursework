namespace Tech_Support_Library
{
    public enum CommunicationRole { Client, Specialist }

    public interface IRequestCommunication
    {
        string ParticipantName { get; }
        int ParticipantId { get; }
        CommunicationRole Role { get; }

        void SendMessage(IRequestCommunication recipient, int requestNumber, string message);
        void ReceiveMessage(IRequestCommunication sender, int requestNumber, string message);
    }
}
