using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Dtos
{
    public record UserDto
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
        public Visibility ProfileImageVisibility { get; set; } = Visibility.Anyone;
        public Visibility EmailVisibility { get; set; } = Visibility.Anyone;
        public Visibility PhoneNumberVisibility { get; set; } = Visibility.Anyone;
        public Visibility UserInterestVisibility { get; set; } = Visibility.Anyone;
        public bool IsBusinessPartner { get; set; }
        public Guid? AdvisorId { get; set; }
        public bool IsActive { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } = false;
        public string Bio { get; set; }
    }
    public record CompanyDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; }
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
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } = false;
        //public ICollection<CompanyServiceDto> CompanySerivces { get; set; }
        public ICollection<CompanyIndustryDto>? CompanyIndustries { get; set; }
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

    public record UserGroupDto
    {
        public Guid UserId { get; set; }
        public Guid GroupId { get; set; }
    }

    public record UserInterestDto
    {
        public Guid UserId { get; set; }
        public Guid InterestId { get; set; }
    }

    public record InterestDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
    }

    public record IndustryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public ICollection<ServiceDto>? Services { get; set; }
    }

    public record ServiceDto
    {
        public Guid Id { get; set; }
        public Guid IndustryId { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
    }

    public record GroupDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
    }

    public record BusinessPartnerRequestDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
    }

    public enum SensitiveProfileFields
    {
        Email,
        PhoneNumber,
        ProfileImage,
        UserInterests
    }
}
