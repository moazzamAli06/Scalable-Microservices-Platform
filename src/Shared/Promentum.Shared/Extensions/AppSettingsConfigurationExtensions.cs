using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Promentum.Shared.Settings;

namespace Promentum.Shared.Extensions
{
    /// <summary>
    /// Extension methods for configuring application settings across microservices.
    /// Provides a standardized way to register configuration objects.
    /// </summary>
    public static class AppSettingsConfigurationExtensions
    {
        /// <summary>
        /// Registers common application settings that are used across multiple services.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection RegisterCommonAppSettings(this IServiceCollection services, IConfiguration configuration)
        {
            // Register common settings used across services
            services.Configure<ApplicationUrlSettings>(configuration.GetSection("MicroservicesUrl"));
            services.Configure<StorageSettings>(configuration.GetSection("StorageSettings"));
            
            return services;
        }

        /// <summary>
        /// Registers JWT settings for authentication services.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection RegisterJwtSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<Promentum.Shared.Settings.JwtSettings>(configuration.GetSection("JwtSettings"));
            return services;
        }

        /// <summary>
        /// Registers mail settings for notification services.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection RegisterMailSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<Promentum.Shared.Common.Setting.MailSettings>(configuration.GetSection("MailSettings"));
            return services;
        }

        /// <summary>
        /// Registers all standard app settings for a typical microservice.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="includeJwtSettings">Whether to include JWT settings (default: false)</param>
        /// <param name="includeMailSettings">Whether to include mail settings (default: false)</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection RegisterStandardAppSettings(
            this IServiceCollection services, 
            IConfiguration configuration,
            bool includeJwtSettings = false,
            bool includeMailSettings = false)
        {
            // Register common settings
            services.RegisterCommonAppSettings(configuration);

            // Conditionally register service-specific settings
            if (includeJwtSettings)
            {
                services.RegisterJwtSettings(configuration);
            }

            if (includeMailSettings)
            {
                services.RegisterMailSettings(configuration);
            }

            return services;
        }

        /// <summary>
        /// Registers custom settings type.
        /// </summary>
        /// <typeparam name="TSettings">The settings type</typeparam>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="sectionName">The configuration section name</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection RegisterSettings<TSettings>(
            this IServiceCollection services, 
            IConfiguration configuration, 
            string sectionName)
            where TSettings : class
        {
            services.Configure<TSettings>(configuration.GetSection(sectionName));
            return services;
        }
    }
}
