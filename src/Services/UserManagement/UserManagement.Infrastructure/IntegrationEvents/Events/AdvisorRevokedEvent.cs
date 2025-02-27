using EventBus.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.IntegrationEvents.Events
{
    public record AdvisorRevokedEvent : IntegrationEvent
    {
        public string UserId { get; set; }

        public AdvisorRevokedEvent(string userId)
        {
            UserId = userId;
        }
    }
}
