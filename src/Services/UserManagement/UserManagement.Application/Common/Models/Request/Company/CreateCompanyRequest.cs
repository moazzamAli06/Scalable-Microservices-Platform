using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.CompanyCategory;
using UserManagement.Application.Common.Models.User;

namespace UserManagement.Application.Common.Models.Request.Company
{
    public class CreateCompanyRequest
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string CvrNumber { get; set; }
        // Frontend check flag: true = CVR-based onboarding, false = manual registration
        public bool IsCvrBasedRegistration { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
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
        public IFormFile? Image { get; set; }
        public InvestmentStage? InvestmentStage { get; set; }
        public InvestmentSize? InvestmentSize { get; set; }
        public InvestmentPreference? InvestmentPreference { get; set; }
        public CompanyType? CompanyType { get; set; }
        //public ICollection<CompanyServiceDto> CompanySerivces { get; set; }
        public ICollection<CompanyIndustryRequest>? CompanyIndustries { get; set; }
        public ICollection<CompanyCategoryRequest>? CompanyCategories { get; set; }
    }
}
