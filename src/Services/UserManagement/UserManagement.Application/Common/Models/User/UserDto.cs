using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Models.User
{
    public record UserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string CvrNumber { get; set; }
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

    public enum Visibility
    {
        OnlyMe,
        OnlyConnects,
        Anyone
    }

    
    public enum SensitiveProfileFields
    {
        Email,
        PhoneNumber,
        ProfileImage,
        UserInterests
    }
}
