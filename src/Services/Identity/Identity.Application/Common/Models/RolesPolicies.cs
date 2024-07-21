using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Application.Common.Models
{
	public class RolesPolicies
	{
		public Dictionary<string, Role> Roles { get; set; } = new Dictionary<string, Role>();

		public class Role
		{
			public List<string> Permissions { get; set; } = new List<string>();
		}
	}
}
