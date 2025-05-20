namespace Web.Promentum.HttpAggregator.Models
{
    public class CompanyProfileData
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? Email { get; set; }
        public string Name { get; set; }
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
        public CompanyType? CompanyType { get; set; }
        public ICollection<CompanyIndustryDto>? CompanyIndustries { get; set; }
    }

    public record CompanyServiceDto
    {
        public Guid CompanyId { get; set; }
        public string Title { get; set; }
        public Guid ServiceId { get; set; }
    }

    public record CompanyIndustryDto
    {
        public Guid CompanyId { get; set; }
        public Guid IndustryId { get; set; }
        public string Title { get; set; }
        public ICollection<CompanyServiceDto>? CompanyServices { get; set; }
    }
}
