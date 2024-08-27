using EventBus.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Infrastructure.IntegrationEvents.Events
{
    public record IdentityUserWelcomeGreetingIntegrationEvent : IntegrationEvent
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }

        public IdentityUserWelcomeGreetingIntegrationEvent(string userId, string email, string content)
        {
            UserId = userId;
            Email = email;
            Content = content;
        }
    }
}
