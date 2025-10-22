using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Domain.Entities
{
    public class User:BaseEntity
    {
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
        public string? Bio { get; set; }
        public virtual User Advisor { get; set; }
        public virtual ICollection<User> Advisees { get; set; } = new List<User>();
        public virtual ICollection<UserGroup> UserGroups { get; set; }
        public virtual ICollection<UserInterest> UserInterests { get; set; }
        public virtual ICollection<BusinessPartnerRequest> BusinessPartnerRequests { get; set; }
        public virtual ICollection<CompanyClaimRequest> ClaimRequests { get; set; }
        public virtual ICollection<CompanyJoinRequest> JoinRequests { get; set; }
        public virtual ICollection<CompanyFavourite> CompanyFavourites { get; set; }
    }

    public enum Visibility
    {
        OnlyMe,
        OnlyConnects,
        Anyone
    }
}
