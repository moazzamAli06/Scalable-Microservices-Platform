using Identity.Application.Common.Handlers;
using Identity.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Identity.Infrastructure.Extensions
{
	public static class AuthorizationConfigurations
	{
		public static IServiceCollection ConfigureAuthorization(this IServiceCollection services, IConfiguration configuration)
		{
			//services.AddScoped<IAuthorizationHandler, PermissionHandler>();
			// Path to your roles_policies.json file
			string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "roles_policies.json");

			// Read JSON file content
			string jsonContent = File.ReadAllText(jsonFilePath);

			// Deserialize JSON to RolesPolicies object
			RolesPolicies rolesPolicies = JsonConvert.DeserializeObject<RolesPolicies>(jsonContent);

			// Configure authorization policies based on JSON
			services.AddAuthorization(options =>
			{
				foreach (var role in rolesPolicies.Roles)
				{
					//options.AddPolicy($"{role.Key}Policy", policy =>
					//{
					//	policy.RequireRole(role.Key);
					//	foreach (var permission in role.Value.Permissions)
					//	{
					//		policy.RequireClaim("permission", permission);
					//	}
					//});
					options.AddPolicy("CreateUserPolicy", policy => policy.RequireClaim("permission", "create_user"));
					options.AddPolicy("DeleteUserPolicy", policy => policy.RequireClaim("permission", "delete_user"));
					options.AddPolicy("UpdateUserPolicy", policy => policy.RequireClaim("permission", "update_user"));
					options.AddPolicy("ViewUserPolicy", policy => policy.RequireClaim("permission", "view_user"));
					options.AddPolicy("AccessAdminEndpointPolicy", policy => policy.RequireClaim("permission", "access_admin_endpoint"));
				}
			});
			// Register roles and policies for DI
			services.AddSingleton(rolesPolicies);
			
			//services.AddAuthorization(config =>
			//{
			//	// We can define custom policies here
			//});

			//services.AddSingleton<IAuthorizationPolicyProvider, CustomAuthorizationPolicyProvider>();
			//services.AddScoped<IAuthorizationHandler, PolicyRoleHandler>();
			//services.AddScoped<IAuthorizationHandler, PolicyRoleWithPermissionHandler>();

			return services;
		}
	}
}
