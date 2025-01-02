using EventBus.Events;

namespace Notification.Infrastructure.IntegrationEvents.Events
{
    // Integration Events notes: 
    // An Event is “something that has happened in the past”, therefore its name has to be past tense
    // An Integration Event is an event that can cause side effects to other microservices, Bounded-Contexts or external systems.
    public record InvitationSentIntegrationEvent : IntegrationEvent
    {
        public string SenderId { get; set; }
        public string ReceiverId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }

        public InvitationSentIntegrationEvent(string senderId, string receiverId, string name, string email, string content)
        {
            SenderId = senderId;
            ReceiverId = receiverId;
            Name = name;
            email = email;
            Content = content;
        }
    }
}
