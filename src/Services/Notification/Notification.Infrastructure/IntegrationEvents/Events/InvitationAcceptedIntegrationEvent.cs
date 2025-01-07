using EventBus.Events;

namespace Notification.Infrastructure.IntegrationEvents.Events
{
    // Integration Events notes: 
    // An Event is “something that has happened in the past”, therefore its name has to be past tense
    // An Integration Event is an event that can cause side effects to other microservices, Bounded-Contexts or external systems.
    public record InvitationAcceptedIntegrationEvent : IntegrationEvent
    {
        public string SenderId { get; set; }
        public string Name { get; set; }
        public string ReceiverId { get; set; }
        public string Content { get; set; }

        public InvitationAcceptedIntegrationEvent(string senderId, string name, string receiverId, string content)
        {
            SenderId = senderId;
            Name = name;
            ReceiverId = receiverId;
            Content = content;
        }
    }
}
