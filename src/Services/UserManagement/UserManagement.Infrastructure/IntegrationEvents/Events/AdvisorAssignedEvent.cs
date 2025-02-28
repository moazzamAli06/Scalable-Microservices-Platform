using EventBus.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.IntegrationEvents.Events
{
    public record AdvisorAssignedEvent : IntegrationEvent
    {
        public string UserId { get; set; }
        public string AdvisorId { get; set; }

        public AdvisorAssignedEvent(string userId, string advisorId)
        {
            UserId = userId;
            AdvisorId = advisorId;
        }
    }
}
