using Promentum.Shared.utility;

namespace Web.Promentum.HttpAggregator.Models
{
    public class ClaimData
    {
        public Guid CompanyId { get; set; }
        public Guid RequestUserId { get; set; }
        public DateTimeOffset CreatedOn { get; set; }
        public ClaimRequestStatus Status { get; set; }
    }

    public class ClaimRequestResponse
    {
        public CompanyProfileData CompanyInfo { get; set; }
        public UserDto UserInfo { get; set; }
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
