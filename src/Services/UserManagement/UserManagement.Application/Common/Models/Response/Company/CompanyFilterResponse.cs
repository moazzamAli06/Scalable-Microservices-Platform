using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.AssociatedUser;
using UserManagement.Application.Common.Models.Claim;
using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.CompanyCategory;
using UserManagement.Application.Common.Models.CompanyFavourite;
using UserManagement.Application.Common.Models.Join;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Common.Models.Response.Company
{
    public class CompanyFilterResponse
    {
        public Guid Id { get; set; }
        public Guid? OwnerId { get; set; }
        public string Name { get; set; }
        public string CvrNumber { get; set; }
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
        public bool IsCompanyOpenToClaim { get; set; }
        public bool IsPublished { get; set; }
        public bool IsUserAssociated { get; set; }
        public bool IsCompanyAlreadyExist { get; set; }
        public bool IsFavourite { get; set; }
        public bool IsAdmin { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public UserManagement.Application.Common.Models.Company.InvestmentStage? InvestmentStage { get; set; }
        public UserManagement.Application.Common.Models.Company.InvestmentSize? InvestmentSize { get; set; }
        public UserManagement.Application.Common.Models.Company.InvestmentPreference? InvestmentPreference { get; set; }
        public bool IsCompanyAlreadyClaimedByUser { get; set; }
        public bool IsPendingJoinRequestByUser { get; set; }
        public UserManagement.Application.Common.Models.Company.CompanyType? CompanyType { get; set; }
        //public ICollection<CompanyServiceDto> CompanySerivces { get; set; }
        public virtual ICollection<AssociatedUserDto> AssociatedUsers { get; set; }
        public ICollection<CompanyIndustryDto>? CompanyIndustries { get; set; }
        public ICollection<CompanyCategoryDto>? CompanyCategories { get; set; }
        public virtual ICollection<CompanyClaimRequestDto>? ClaimRequests { get; set; }
        public virtual ICollection<CompanyJoinRequestDto> JoinRequests { get; set; }
        public virtual ICollection<CompanyFavouriteDto>? CompanyFavourites { get; set; }
    }
}
