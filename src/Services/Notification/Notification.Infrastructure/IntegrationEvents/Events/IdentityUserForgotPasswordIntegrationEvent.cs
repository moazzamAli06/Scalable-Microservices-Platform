using EventBus.Events;

namespace Notification.Infrastructure.IntegrationEvents.Events
{
    // Integration Events notes: 
    // An Event is “something that has happened in the past”, therefore its name has to be past tense
    // An Integration Event is an event that can cause side effects to other microservices, Bounded-Contexts or external systems.
    public record IdentityUserForgotPasswordIntegrationEvent: IntegrationEvent
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }

        public IdentityUserForgotPasswordIntegrationEvent(string userId, string email, string content)
        {
            UserId = userId;
            Email = email;
            Content = content;
        }
    }
}
