using Identity.Application.Common.Handlers;
using Identity.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Promentum.Shared.Settings;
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
			// Deserialize JSON to RolesPolicies object
			var rolesPolicies = RolesPolicies.GetRoles();

			// Configure authorization policies based on JSON
			services.AddAuthorization(options =>
			{
				foreach (var role in rolesPolicies)
				{
					//options.AddPolicy($"{role.Key}Policy", policy =>
					//{
					//	policy.RequireRole(role.Key);
					//	foreach (var permission in role.Value.Permissions)
					//	{
					//		policy.RequireClaim("permission", permission);
					//	}
					//});
					//options.AddPolicy("CreateUserPolicy", policy => policy.RequireClaim("permission", "create_user"));
					//options.AddPolicy("DeleteUserPolicy", policy => policy.RequireClaim("permission", "delete_user"));
					//options.AddPolicy("UpdateUserPolicy", policy => policy.RequireClaim("permission", "update_user"));
					//options.AddPolicy("ViewUserPolicy", policy => policy.RequireClaim("permission", "view_user"));
					//options.AddPolicy("AccessAdminEndpointPolicy", policy => policy.RequireClaim("permission", "access_admin_endpoint"));
					foreach (var permission in role.Value.Permissions)
					{
						options.AddPolicy($"{permission}Policy", policy =>
						{
							policy.RequireRole(role.Key);
							foreach (var permission in role.Value.Permissions)
							{
								policy.RequireClaim("permission", permission);
							}
						});
					}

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
