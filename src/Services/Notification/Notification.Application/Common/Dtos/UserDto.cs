using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Application.Common.Dtos
{
    public record UserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? SocialMediaUrl { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsBusinessPartner { get; set; }
        public Guid? AdvisorId { get; set; }
        public bool IsActive { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } = false;
    }

    public record NotificationDto
    {
        public Guid Id { get; set; }
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }
        public string SenderName { get; set; }
        public string SenderProfileImageUrl { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public bool IsRead { get; set; }
        public NotificationType Type { get; set; }
        public Guid? RelatedEntityId { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } = false;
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
