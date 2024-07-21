using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Domain.Entities
{
	public class ApplicationRole : Microsoft.AspNetCore.Identity.IdentityRole<Guid>
	{
		public ICollection<ApplicationUserRole> UserRoles { get; set; }
	}
}
