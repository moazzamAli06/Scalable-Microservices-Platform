using EventBus.Events;

namespace Network.Infrastructure.IntegrationEvents.Events
{
    // Integration Events notes: 
    // An Event is “something that has happened in the past”, therefore its name has to be past tense
    // An Integration Event is an event that can cause side effects to other microservices, Bounded-Contexts or external systems.
    public record InvitationAcceptedIntegrationEvent : IntegrationEvent
    {
        public string ConnectedUserId { get; set; }
        public string Content { get; set; }

        public InvitationAcceptedIntegrationEvent(string connectedUserId, string content)
        {
            ConnectedUserId = connectedUserId;
            Content = content;
        }
    }
}
