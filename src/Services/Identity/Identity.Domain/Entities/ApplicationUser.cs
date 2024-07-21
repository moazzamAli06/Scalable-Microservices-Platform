using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Domain.Entities
{
	public class ApplicationUser : Microsoft.AspNetCore.Identity.IdentityUser<Guid>
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string City { get; set; }
		public string Country { get; set; }
		public DateTimeOffset? DateOfBirth { get; set; } = DateTimeOffset.Now.ToUniversalTime();
		public double? Latitude { get; set; }
		public double? Longitude { get; set; }
		public string PhoneNumber { get; set; }
		public DateTimeOffset CreatedDateTime { get; set; } = DateTimeOffset.Now.ToUniversalTime();
		public bool IsActive { get; set; } = true;
		public virtual ICollection<ApplicationUserRole> UserRoles { get; set; }
		public virtual ICollection<ApplicationRefreshToken> RefreshTokens { get; set; }
	}
}
