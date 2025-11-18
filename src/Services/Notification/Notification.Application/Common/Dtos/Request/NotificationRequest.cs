using Notification.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Application.Common.Dtos.Request
{
    internal class NotificationRequest
    {
        public Guid UserId { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public bool IsRead { get; set; }
        public NotificationType Type { get; set; }
    }

    public enum NotificationType
    {
        WelcomeGreetings,
        InviteToConnect,
        IniteAccepted,
        MessageReceived,
        AdvisorAssigned,
        ResourceRecommendation,
        Recommendation,
        CompanyJoinAccepted,
        CompanyClaimAccepted
    }
}
