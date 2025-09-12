using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Promentum.Shared.Settings;

namespace Promentum.Shared.Extensions
{
    /// <summary>
    /// Extension methods for configuring authorization policies across microservices.
    /// Provides a standardized way to set up role-based and permission-based authorization.
    /// </summary>
    public static class AuthorizationConfigurationExtensions
    {
        /// <summary>
        /// Configures authorization policies based on application permissions.
        /// This method reads the permissions configuration and creates policies for each permission.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration (currently unused but kept for consistency)</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureAuthorization(this IServiceCollection services, IConfiguration configuration)
        {
            // Get application permissions from the shared settings
            var permissions = Permission.GetApplicationPermissions();

            // Configure authorization policies based on JSON configuration
            services.AddAuthorization(options =>
            {
                foreach (var module in permissions)
                {
                    foreach (var permission in module.Permissions)
                    {
                        var policyName = $"{module.Module}.{permission}";
                        options.AddPolicy(policyName, policy =>
                        {
                            policy.RequireClaim("permission", policyName);
                        });
                    }
                }
            });

            return services;
        }

        /// <summary>
        /// Configures authorization policies with custom policy configuration.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="configurePolicies">Action to configure additional authorization policies</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureAuthorization(
            this IServiceCollection services, 
            IConfiguration configuration,
            Action<AuthorizationOptions> configurePolicies)
        {
            // Configure standard authorization
            services.ConfigureAuthorization(configuration);

            // Apply custom policy configuration
            services.Configure<AuthorizationOptions>(configurePolicies);

            return services;
        }

        /// <summary>
        /// Configures authorization with custom permission source.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="permissions">Custom permissions configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureAuthorization(
            this IServiceCollection services, 
            IConfiguration configuration,
            IEnumerable<ModulePermissions> permissions)
        {
            services.AddAuthorization(options =>
            {
                foreach (var module in permissions)
                {
                    foreach (var permission in module.Permissions)
                    {
                        var policyName = $"{module.Module}.{permission}";
                        options.AddPolicy(policyName, policy =>
                        {
                            policy.RequireClaim("permission", policyName);
                        });
                    }
                }
            });

            return services;
        }
    }
}
