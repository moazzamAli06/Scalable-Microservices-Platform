namespace Web.Promentum.HttpAggregator.Models
{
    public class UserProfileData
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string? Headline { get; set; }
        public string? PhoneNumber { get; set; }
        public string? BusinessCompanyName { get; set; }
        public string? BusinessCompanyPosition { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstaUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? ImageUrl { get; set; }
        public Visibility ProfileImageVisibility { get; set; } = Visibility.Anyone;
        public Visibility EmailVisibility { get; set; } = Visibility.Anyone;
        public Visibility PhoneNumberVisibility { get; set; } = Visibility.Anyone;
        public Visibility UserInterestVisibility { get; set; } = Visibility.Anyone;
        public bool IsBusinessPartner { get; set; }
        public Guid? AdvisorId { get; set; }
        public Guid? BusinessCompanyId { get; set; }
        public Guid? HoldingCompanyId { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? Bio { get; set; }
        public UserStatus? Status { get; set; }
    }

    public enum UserStatus
    {
        NotConnected,
        Connected,
        Invited,
        Inviter
    }
    public enum Visibility
    {
        OnlyMe,
        OnlyConnects,
        Anyone
    }
    public enum CompanyType
    {
        Holding,
        Business
    }

    public record UserInterestDto
    {
        public Guid UserId { get; set; }
        public Guid InterestId { get; set; }
    }
}
