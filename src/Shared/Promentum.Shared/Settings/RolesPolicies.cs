using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Settings
{
	public static class RolesPolicies
	{
		private static Dictionary<string, Role> roles = new Dictionary<string, Role>();

		public class Role
		{
			public List<string> Permissions { get; set; } = new List<string>();
		}

		static RolesPolicies()
		{
			var jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "roles_policies.json");

			if (!File.Exists(jsonFilePath))
				throw new FileNotFoundException("Roles policies file not found.");

			var jsonContent = File.ReadAllText(jsonFilePath);
			var rolesPolicies = JsonConvert.DeserializeObject<RolesPoliciesData>(jsonContent);

			if (rolesPolicies != null && rolesPolicies.Roles != null)
			{
				roles = rolesPolicies.Roles;
			}
		}

		public static Dictionary<string, Role> GetRoles()
		{
			return roles;
		}

		private class RolesPoliciesData
		{
			public Dictionary<string, Role> Roles { get; set; }
		}
	}
}
