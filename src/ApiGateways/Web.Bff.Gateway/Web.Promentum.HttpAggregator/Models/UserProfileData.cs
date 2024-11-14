namespace Web.Promentum.HttpAggregator.Models
{
    public class UserProfileData
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string? Headline { get; set; }
        public string? PhoneNumber { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? InstaUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? ImageUrl { get; set; }
        public Visibility ProfileVisibility { get; set; } = Visibility.Anyone;
        public bool IsBusinessPartner { get; set; }
        public Guid? AdvisorId { get; set; }
        public bool IsEmailVisible { get; set; }
        public bool IsPhoneNumberVisible { get; set; }
        public bool IsSocialMediaUrlVisible { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? Bio { get; set; }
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
