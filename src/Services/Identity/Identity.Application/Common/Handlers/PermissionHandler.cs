using Identity.Application.Common.Models;
using Identity.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Application.Common.Handlers
{
	public class PermissionRequirement : IAuthorizationRequirement
	{
		public string Permission { get; private set; }

		public PermissionRequirement(string permission)
		{
			Permission = permission;
		}
	}
	public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly IConfiguration _configuration;

		public PermissionHandler(UserManager<ApplicationUser> userManager, IConfiguration configuration)
		{
			_userManager = userManager;
			_configuration = configuration;
		}

		protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
		{
			if (context.User == null)
			{
				return;
			}

			var user = await _userManager.GetUserAsync(context.User);
			if (user == null)
			{
				return;
			}

			var roles = await _userManager.GetRolesAsync(user);
			var permissions = new List<string>();

			// Path to your roles_policies.json file
			string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "roles_policies.json");

			// Read JSON file content
			string jsonContent = File.ReadAllText(jsonFilePath);

			// Deserialize JSON to RolesPolicies object
			RolesPolicies rolesPolicies = JsonConvert.DeserializeObject<RolesPolicies>(jsonContent);

			//var rolePermissions = _configuration.GetSection("Roles").Get<Dictionary<string, List<string>>>();

			foreach (var role in roles)
			{
				if (rolesPolicies.Roles.ContainsKey(role))
				{
					permissions.AddRange(rolesPolicies.Roles[role].Permissions);
				}
			}

			if (permissions.Contains(requirement.Permission))
			{
				context.Succeed(requirement);
			}
		}
	}
}
