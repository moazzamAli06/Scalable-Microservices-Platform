namespace Web.Promentum.HttpAggregator.Models
{
    public class CompanyProfileData
    {
        public Guid Id { get; set; }
        public string? Email { get; set; }
        public string Name { get; set; }
        public string? CvrNumber { get; set; }
        public string? ImageUrl { get; set; }
        public string? Position { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? Zipcode { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? WebsiteUrl { get; set; }
        public bool IsActive { get; set; }
        public bool IsAssociated { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsCompanyAlreadyExist { get; set; }
        public bool IsCompanyOpenToClaim { get; set; }
        public bool IsCompanyAlreadyClaimedByUser { get; set; }
        public bool IsPendingJoinRequestByUser { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public InvestmentStage? InvestmentStage { get; set; }
		public InvestmentSize? InvestmentSize { get; set; }
		public InvestmentPreference? InvestmentPreference { get; set; }
		public CompanyType? CompanyType { get; set; }
        public virtual ICollection<AssociatedUserDto> AssociatedUsers { get; set; }
        public ICollection<CompanyIndustryDto>? CompanyIndustries { get; set; }
        public ICollection<CompanyCategoryDto>? CompanyCategories { get; set; }
    }
	public enum InvestmentStage
	{
		Early = 1,
		Late = 2,
		Turnaround = 3
	}
	public enum InvestmentSize
	{
		Upto_250k = 1,
		Above_1M = 2,
		Below_1M = 3
	}
	public enum InvestmentPreference
	{
		Venture_capital_cases = 1,
		Traditional_cases = 2
	}
	public record CompanyServiceDto
    {
        public Guid CompanyId { get; set; }
        public string Title { get; set; }
        public Guid ServiceId { get; set; }
    }
    public record CompanyCategoryDto
    {
        public Guid CompanyId { get; set; }
        public Guid CategoryId { get; set; }
        public string Title { get; set; }
    }
    public record CompanyIndustryDto
    {
        public Guid CompanyId { get; set; }
        public Guid IndustryId { get; set; }
        public string Title { get; set; }
        public ICollection<CompanyServiceDto>? CompanyServices { get; set; }
    }
    public class AssociatedUserDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid CompanyId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Position { get; set; }
        public string? ImageUrl { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsDefault { get; set; } = false;
        public AssociatedUserType AssociatedUserType { get; set; }
        public string? BusinessCompanyPosition { get; set; }
        public string? BusinessCompanyName { get; set; }
        public Guid? BusinessCompanyId { get; set; }
    }
    public enum AssociatedUserType
    {
        Admin = 1,
        Member = 2,
        Contributor = 3,
        All = 4,
        Pending = 5
    }
}
