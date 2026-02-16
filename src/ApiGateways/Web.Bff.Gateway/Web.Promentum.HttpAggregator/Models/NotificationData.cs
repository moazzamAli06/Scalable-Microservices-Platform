using Promentum.Shared.utility;

namespace Web.Promentum.HttpAggregator.Models
{
    public class NotificationData
    {
        public Guid Id { get; set; }
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }
        public string SenderName { get; set; }
        public string SenderProfileImageUrl { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public bool IsRead { get; set; }
        public UserStatus? Status { get; set; }
        public Visibility ProfileImageVisibility { get; set; } = Visibility.Anyone;
        public Visibility EmailVisibility { get; set; } = Visibility.Anyone;
        public Visibility PhoneNumberVisibility { get; set; } = Visibility.Anyone;
        public Visibility UserInterestVisibility { get; set; } = Visibility.Anyone;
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
