using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Dtos
{
    public record UserDto
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? SocialMediaUrl { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsBusinessPartner { get; set; }
        public Guid? AdvisorId { get; set; }
        public bool IsActive { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
    public record CompanyDto
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string? ImageUrl { get; set; }
        public int? Position { get; set; }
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
    }
    public enum CompanyType
    {
        Holding,
        Business
    }
    public record CompanyServiceDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int ServiceId { get; set; }
    }

    public record CompanyExpertyDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int ExpertyId { get; set; }
    }

    public record UserGroupDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int GroupId { get; set; }
    }

    public record UserInterestDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int InterestId { get; set; }
    }

    public record InterestDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
    }

    public record ExpertyDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
    }

    public record ServiceDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
    }

    public record GroupDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
    }

    public record BusinessPartnerRequestDto
    {
        public Guid Id { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public string Status { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
    }
}
