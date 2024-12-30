using EventBus.Events;

namespace Notification.Infrastructure.IntegrationEvents.Events
{
    // Integration Events notes: 
    // An Event is “something that has happened in the past”, therefore its name has to be past tense
    // An Integration Event is an event that can cause side effects to other microservices, Bounded-Contexts or external systems.
    public record InvitationSentIntegrationEvent : IntegrationEvent
    {
        public string ConnectedUserId { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }

        public InvitationSentIntegrationEvent(string connectedUserId, string email, string content)
        {
            ConnectedUserId = connectedUserId;
            email = email;
            Content = content;
        }
    }
}
