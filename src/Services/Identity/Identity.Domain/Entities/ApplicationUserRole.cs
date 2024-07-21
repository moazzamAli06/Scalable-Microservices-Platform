using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Domain.Entities
{
	public class ApplicationUserRole : Microsoft.AspNetCore.Identity.IdentityUserRole<Guid>
	{
		public ApplicationUser User { get; set; }
		public ApplicationRole Role { get; set; }
	}
}
