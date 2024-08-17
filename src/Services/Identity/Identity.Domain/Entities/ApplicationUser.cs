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
		public string Name { get; set; }
		public DateTimeOffset CreateAt { get; set; } = DateTimeOffset.Now.ToUniversalTime();
		public DateTimeOffset ModifiedAt { get; set; } = DateTimeOffset.Now.ToUniversalTime();
		public string? ModifiedBy { get; set; }
		public bool IsActive { get; set; } = true;
		public virtual ICollection<ApplicationUserRole> UserRoles { get; set; }
		public virtual ICollection<ApplicationRefreshToken> RefreshTokens { get; set; }
	}
}
