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

namespace UserManagement.Infrastructure.Extensions
{
	public static class AuthorizationConfigurations
	{
		public static IServiceCollection ConfigureAuthorization(this IServiceCollection services, IConfiguration configuration)
		{

            // Deserialize JSON to RolesPolicies object
            var root = Permission.GetApplicationPermissions();

            // Configure authorization policies based on JSON
            services.AddAuthorization(options =>
            {
                foreach (var item in root)
                {
                    foreach (var permission in item.Permissions)
                    {
                        options.AddPolicy($"{item.Module}.{permission}", policy =>
                        {
                            policy.RequireClaim("permission", $"{item.Module}.{permission}");
                        });
                    }

                }
            });

			return services;
		}
	}
}
