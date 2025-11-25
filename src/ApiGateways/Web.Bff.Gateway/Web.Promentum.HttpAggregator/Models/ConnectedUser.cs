using Promentum.Shared.utility;

namespace Web.Promentum.HttpAggregator.Models
{
    public class ConnectedUser
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string? ImageUrl { get; set; }
        public Guid? LastMessageSenderId { get; set; }
        public int UnreadMessageCount { get; set; }
        public string LastMessage { get; set; }
        public bool IsActive { get; set; }
        public OnlineStatus? Status { get; set; }
        public SubscriptionType SubscriptionType { get; set; }
        public DateTimeOffset? LastConversationTime { get; set; }
        public Visibility ProfileImageVisibility { get; set; } = Visibility.Anyone;
        public Visibility EmailVisibility { get; set; } = Visibility.Anyone;
        public Visibility PhoneNumberVisibility { get; set; } = Visibility.Anyone;
        public Visibility UserInterestVisibility { get; set; } = Visibility.Anyone;
        public string? BusinessCompanyPosition { get; set; }
        public string? BusinessCompanyName { get; set; }
        public Guid? BusinessCompanyId { get; set; }
    }
    public enum OnlineStatus
    {
        Online,
        Away,
        Offline
    }
}
