using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AutoMapper;

namespace Promentum.Shared.Extensions
{
    /// <summary>
    /// Builder pattern for configuring microservices with standardized settings.
    /// This class provides a fluent API for configuring common services across all microservices.
    /// </summary>
    public static class ServiceConfigurationBuilder
    {
        /// <summary>
        /// Configures a microservice with standard settings including database, authorization, and other common services.
        /// Note: Authentication, Redis, EventBus, and other service-specific configurations should be added by individual services.
        /// </summary>
        /// <typeparam name="TDbContext">The DbContext type for this service</typeparam>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="connectionStringName">The name of the connection string in configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureMicroservice<TDbContext>(
            this IServiceCollection services,
            IConfiguration configuration,
            string connectionStringName = "DefaultConnection")
            where TDbContext : DbContext
        {
            // Register MVC services
            services.AddControllers();

            // Configure common app settings
            services.RegisterCommonAppSettings(configuration);

            // Configure database
            services.ConfigureDatabase<TDbContext>(configuration, connectionStringName);

            // Configure authorization
            services.ConfigureAuthorization(configuration);

            // Add AutoMapper
            services.AddAutoMapper(typeof(ServiceConfigurationBuilder));

            return services;
        }

        /// <summary>
        /// Configures a microservice with standard settings including database, authorization, and other common services.
        /// This method provides a comprehensive configuration setup for microservices.
        /// </summary>
        /// <typeparam name="TDbContext">The DbContext type for this service</typeparam>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="environment">The hosting environment</param>
        /// <param name="options">Configuration options</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddStandardMicroserviceConfiguration<TDbContext>(
            this IServiceCollection services,
            IConfiguration configuration,
            Microsoft.AspNetCore.Hosting.IWebHostEnvironment environment,
            MicroserviceConfigurationOptions? options = null)
            where TDbContext : DbContext
        {
            options ??= new MicroserviceConfigurationOptions();

            // Register MVC services
            services.AddControllers();

            // Register common app settings
            services.RegisterStandardAppSettings(
                configuration, 
                options.IncludeJwtSettings, 
                options.IncludeMailSettings);

            // Configure database
            if (options.ConfigureDatabase)
            {
                services.ConfigureDatabase<TDbContext>(configuration, options.ConnectionStringKey);
            }

            // Configure Authentication
            if (options.ConfigureAuthentication)
            {
                services.ConfigureAuthentication(configuration);
            }

            // Configure authorization
            if (options.ConfigureAuthorization)
            {
                services.ConfigureAuthorization(configuration);
            }

            // Configure CORS
            if (options.ConfigureCors)
            {
                services.ConfigureCorsPolicy(environment, options.CorsPolicyName);
            }

            // Configure Event Bus
            if (options.ConfigureEventBus)
            {
                services.AddEventBus(configuration);
            }

            // Configure Redis Cache
            if (options.ConfigureRedisCache)
            {
                services.ConfigureRedisCache(environment, configuration);
            }

            // Configure Health Checks
            if (options.ConfigureHealthChecks)
            {
                services.ConfigureHealthCheckService(configuration, options.ServiceName, options.ConnectionStringKey);
            }

            // Configure SignalR
            if (options.ConfigureSignalR)
            {
                services.ConfigureSignalR(environment, configuration, options.SignalRChannelPrefix);
            }

            // Configure AutoMapper
            if (options.ConfigureAutoMapper && options.AutoMapperAssemblies != null)
            {
                foreach (var assembly in options.AutoMapperAssemblies)
                {
                    services.AddAutoMapper(assembly);
                }
            }

            // Configure API Versioning
            if (options.ConfigureApiVersioning)
            {
                services.ConfigureVersion(options.ApiVersion, options.EnableApiVersioning);
            }

            // Configure Swagger
            if (options.ConfigureSwagger)
            {
                services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc(options.SwaggerVersion, new Microsoft.OpenApi.Models.OpenApiInfo
                    {
                        Title = options.SwaggerTitle,
                        Version = options.SwaggerVersion,
                        Description = options.SwaggerDescription
                    });
                });
            }

            return services;
        }
    }

    /// <summary>
    /// Configuration options for microservice setup.
    /// </summary>
    public class MicroserviceConfigurationOptions
    {
        /// <summary>
        /// Whether to configure database (default: true)
        /// </summary>
        public bool ConfigureDatabase { get; set; } = true;

        /// <summary>
        /// Whether to configure authentication (default: true)
        /// </summary>
        public bool ConfigureAuthentication { get; set; } = true;

        /// <summary>
        /// Whether to configure authorization (default: true)
        /// </summary>
        public bool ConfigureAuthorization { get; set; } = true;

        /// <summary>
        /// Whether to configure CORS (default: true)
        /// </summary>
        public bool ConfigureCors { get; set; } = true;

        /// <summary>
        /// Whether to configure Event Bus (default: true)
        /// </summary>
        public bool ConfigureEventBus { get; set; } = true;

        /// <summary>
        /// Whether to configure Redis Cache (default: true)
        /// </summary>
        public bool ConfigureRedisCache { get; set; } = true;

        /// <summary>
        /// Whether to configure Health Checks (default: true)
        /// </summary>
        public bool ConfigureHealthChecks { get; set; } = true;

        /// <summary>
        /// The name of the service for health check identification (default: "Service")
        /// </summary>
        public string ServiceName { get; set; } = "Service";

        /// <summary>
        /// Whether to configure SignalR (default: false)
        /// </summary>
        public bool ConfigureSignalR { get; set; } = false;

        /// <summary>
        /// The Redis channel prefix for SignalR (default: "Promentum")
        /// </summary>
        public string SignalRChannelPrefix { get; set; } = "Promentum";

        /// <summary>
        /// Whether to configure AutoMapper (default: true)
        /// </summary>
        public bool ConfigureAutoMapper { get; set; } = true;

        /// <summary>
        /// Whether to configure API Versioning (default: true)
        /// </summary>
        public bool ConfigureApiVersioning { get; set; } = true;

        /// <summary>
        /// Whether to configure Swagger (default: true)
        /// </summary>
        public bool ConfigureSwagger { get; set; } = true;

        /// <summary>
        /// Whether to include JWT settings (default: false)
        /// </summary>
        public bool IncludeJwtSettings { get; set; } = false;

        /// <summary>
        /// Whether to include mail settings (default: false)
        /// </summary>
        public bool IncludeMailSettings { get; set; } = false;

        /// <summary>
        /// Connection string configuration key (default: "ConnectionString")
        /// </summary>
        public string ConnectionStringKey { get; set; } = "ConnectionString";

        /// <summary>
        /// CORS policy name (default: "AllowSpecificOrigins")
        /// </summary>
        public string CorsPolicyName { get; set; } = "AllowSpecificOrigins";

        /// <summary>
        /// API version (default: ApiVersion.Default)
        /// </summary>
        public ApiVersion ApiVersion { get; set; } = ApiVersion.Default;

        /// <summary>
        /// Whether to enable API versioning (default: true)
        /// </summary>
        public bool EnableApiVersioning { get; set; } = true;

        /// <summary>
        /// Assemblies for AutoMapper configuration
        /// </summary>
        public System.Reflection.Assembly[]? AutoMapperAssemblies { get; set; }

        /// <summary>
        /// Swagger version (default: "v1")
        /// </summary>
        public string SwaggerVersion { get; set; } = "v1";

        /// <summary>
        /// Swagger title
        /// </summary>
        public string SwaggerTitle { get; set; } = "API";

        /// <summary>
        /// Swagger description
        /// </summary>
        public string SwaggerDescription { get; set; } = "Microservice API";
    }
}