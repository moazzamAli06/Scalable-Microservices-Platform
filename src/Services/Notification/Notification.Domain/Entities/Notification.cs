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
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public bool IsRead { get; set; }
        public NotificationType Type { get; set; }
        public Guid? RelatedEntityId { get; set; }
        [ForeignKey(nameof(SenderId))]
        public virtual User SenderUser { get; set; }

        [ForeignKey(nameof(ReceiverId))]
        public virtual User ReceiverUser { get; set; }

    }

    public enum NotificationType
    {
        WelcomeGreetings,
        InviteToConnect,
        InviteAccepted,
        InviteRejected,
        MessageReceived,
        AdvisorAssigned,
        AdvisorRevoked,
        ResourceRecommendation,
        Recommendation,
        CompanyJoinRequested,
        CompanyJoinAccepted,
        CompanyJoinRequestRejected,
        CompanyClaimAccepted
    }
}
