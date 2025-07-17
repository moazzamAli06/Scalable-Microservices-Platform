using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.Company
{
    public record CompanyDto
    {
        public Guid Id { get; set; }
        public Guid? OwnerId { get; set; }
        public string Name { get; set; }
        public string CvrNumber { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ImageUrl { get; set; }
        public int? Position { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? Zipcode { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? WebsiteUrl { get; set; }
        public CompanyType? CompanyType { get; set; }
        public InvestmentStage? InvestmentStage { get; set; }
        public InvestmentSize? InvestmentSize { get; set; }
        public InvestmentPreference? InvestmentPreference { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsPublished { get; set; }
        //public ICollection<CompanyServiceDto> CompanySerivces { get; set; }
        public ICollection<CompanyIndustryDto>? CompanyIndustries { get; set; }
    }
   
    public enum CompanyType
    {
        Holding,
        Business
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
    public record CompanyIndustryRequest
    {
        public Guid? CompanyId { get; set; }
        public Guid IndustryId { get; set; }
        //public ICollection<CompanyServiceRequest>? CompanyServices { get; set; }
    }
    public record CompanyIndustryDto
    {
        public Guid CompanyId { get; set; }
        public Guid IndustryId { get; set; }
        public ICollection<CompanyServiceDto>? CompanyServices { get; set; }
    }
    public record CompanyServiceDto
    {
        public Guid CompanyId { get; set; }
        public Guid ServiceId { get; set; }
    }
    public record CompanyServiceRequest
    {
        public Guid? CompanyId { get; set; }
        public Guid ServiceId { get; set; }
    }
}
