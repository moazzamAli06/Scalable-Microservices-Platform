using Promentum.Shared.utility;

namespace Web.Promentum.HttpAggregator.Models
{
    public class ClaimData
    {
        public Guid CompanyId { get; set; }
        public Guid RequestUserId { get; set; }
        public string SenderName { get; set; }
        public string SenderProfileImageUrl { get; set; }
        public Visibility ProfileImageVisibility { get; set; } = Visibility.Anyone;
        public Visibility EmailVisibility { get; set; } = Visibility.Anyone;
        public DateTimeOffset CreatedOn { get; set; }
        public ClaimRequestStatus Status { get; set; }
    }

    public enum ClaimRequestStatus
    {
        Pending,
        Accepted,
        Rejected
    }
}
