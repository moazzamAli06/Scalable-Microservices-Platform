using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class Company : BaseEntity
    {
        public string CvrNumber { get; set; }
        // Indicates how the company was registered: true = via CVR lookup, false = manual registration
        public bool IsCvrBasedRegistration { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; }
        public string? Position { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? Zipcode { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? WebsiteUrl { get; set; }
        public bool IsActive { get; set; }
        public bool IsPublished { get; set; }
        public CompanyType? CompanyType { get; set; }
        public InvestmentStage? InvestmentStage { get; set; }
        public InvestmentSize? InvestmentSize { get; set; }
        public InvestmentPreference? InvestmentPreference { get; set; }
        public virtual ICollection<CompanyIndustry> CompanyIndustries { get; set; }
        public virtual ICollection<AssociatedUser> AssociatedUsers { get; set; }
        public virtual ICollection<BroadcastMessage> BroadcastMessages { get; set; }
        public virtual ICollection<CompanyCategory> CompanyCategories { get; set; }
        public virtual ICollection<CompanyClaimRequest> ClaimRequests { get; set; }
        public virtual ICollection<CompanyFavourite> CompanyFavourites { get; set; }
        public virtual ICollection<CompanyJoinRequest> JoinRequests { get; set; }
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
}
