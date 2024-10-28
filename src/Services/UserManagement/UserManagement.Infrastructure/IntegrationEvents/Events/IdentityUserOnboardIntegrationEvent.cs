using EventBus.Events;

namespace UserManagement.Infrastructure.IntegrationEvents.Events
{
    // Integration Events notes: 
    // An Event is “something that has happened in the past”, therefore its name has to be past tense
    // An Integration Event is an event that can cause side effects to other microservices, Bounded-Contexts or external systems.
    public record IdentityUserOnboardedIntegrationEvent : IntegrationEvent
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string SubscriptionPlan { get; set; }

        public IdentityUserOnboardedIntegrationEvent(string userId, string email, string name, string subscriptionPlan)
        {
            UserId = userId;
            Email = email;
            Name = name;
            SubscriptionPlan = subscriptionPlan;
        }
    }
}
