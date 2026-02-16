using EventBus.Events;

namespace Notification.Infrastructure.IntegrationEvents.Events
{
    public record InvitationRejectedIntegrationEvent : IntegrationEvent
    {
        public string SenderId { get; set; }
        public string Name { get; set; }
        public string ReceiverId { get; set; }
        public string Content { get; set; }

        public InvitationRejectedIntegrationEvent(string senderId, string name, string receiverId, string content)
        {
            SenderId = senderId;
            Name = name;
            ReceiverId = receiverId;
            Content = content;
        }
    }
}
