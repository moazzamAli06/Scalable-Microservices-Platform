using EventBus.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.IntegrationEvents.Events
{
    public record UpdateUserNameIntegrationEvent : IntegrationEvent
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }

        public UpdateUserNameIntegrationEvent(string userId, string email, string name)
        {
            UserId = userId;
            Email = email;
            Name = name;
        }
    }
}
