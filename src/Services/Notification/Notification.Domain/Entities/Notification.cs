using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Domain.Entities
{
    public class Notification:BaseEntity
    {
        public Guid UserId { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public bool IsRead { get; set; }
        public NotificationType Type { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }

    }

    public enum NotificationType
    {
        WelcomeGreetings,
        InviteToConnect,
        IniteAccepted,
        MessageReceived,
        AdvisorAssigned,
        ResourceRecommendation,
        Recommendation
    }
}
