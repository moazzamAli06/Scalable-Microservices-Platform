using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace Promentum.Shared.Extensions
{
    /// <summary>
    /// Extension methods for configuring health checks across microservices.
    /// Provides a standardized way to set up health monitoring for databases and external services.
    /// </summary>
    public static class HealthCheckConfigurationExtensions
    {
        /// <summary>
        /// Configures health checks for microservices with database and optional external service checks.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="serviceName">The name of the service for identification</param>
        /// <param name="connectionStringKey">The configuration key for the database connection string</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureHealthCheckService(
            this IServiceCollection services,
            IConfiguration configuration,
            string serviceName = "Service",
            string connectionStringKey = "DefaultConnection")
        {
            var hcBuilder = services.AddHealthChecks();

            // Add self health check
            hcBuilder.AddCheck("self", () => HealthCheckResult.Healthy());

            // Add database health check
            var connectionString = configuration[connectionStringKey];
            if (!string.IsNullOrEmpty(connectionString))
            {
                hcBuilder.AddNpgSql(
                    connectionString,
                    name: $"{serviceName}DB-check",
                    tags: new string[] { $"{serviceName.ToLower()}db", "database" });
            }

            return services;
        }

        /// <summary>
        /// Configures health checks with custom database connection string.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="connectionString">The database connection string</param>
        /// <param name="serviceName">The name of the service for identification</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureHealthCheckServiceWithConnectionString(
            this IServiceCollection services,
            IConfiguration configuration,
            string connectionString,
            string serviceName = "Service")
        {
            var hcBuilder = services.AddHealthChecks();

            // Add self health check
            hcBuilder.AddCheck("self", () => HealthCheckResult.Healthy());

            // Add database health check
            if (!string.IsNullOrEmpty(connectionString))
            {
                hcBuilder.AddNpgSql(
                    connectionString,
                    name: $"{serviceName}DB-check",
                    tags: new string[] { $"{serviceName.ToLower()}db", "database" });
            }

            return services;
        }

        /// <summary>
        /// Configures health checks with additional custom checks.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="serviceName">The name of the service for identification</param>
        /// <param name="connectionStringKey">The configuration key for the database connection string</param>
        /// <param name="configureAdditionalChecks">Action to configure additional health checks</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureHealthCheckService(
            this IServiceCollection services,
            IConfiguration configuration,
            string serviceName,
            string connectionStringKey,
            Action<IHealthChecksBuilder> configureAdditionalChecks)
        {
            var hcBuilder = services.AddHealthChecks();

            // Add self health check
            hcBuilder.AddCheck("self", () => HealthCheckResult.Healthy());

            // Add database health check
            var connectionString = configuration[connectionStringKey];
            if (!string.IsNullOrEmpty(connectionString))
            {
                hcBuilder.AddNpgSql(
                    connectionString,
                    name: $"{serviceName}DB-check",
                    tags: new string[] { $"{serviceName.ToLower()}db", "database" });
            }

            // Configure additional checks
            configureAdditionalChecks(hcBuilder);

            return services;
        }

        /// <summary>
        /// Adds EventBus health check (RabbitMQ) to the health checks builder.
        /// </summary>
        /// <param name="hcBuilder">The health checks builder</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="serviceName">The name of the service for identification</param>
        /// <returns>The health checks builder for chaining</returns>
        public static IHealthChecksBuilder AddEventBusHealthCheck(
            this IHealthChecksBuilder hcBuilder,
            IConfiguration configuration,
            string serviceName = "Service")
        {
            var eventBusConnection = configuration["EventBusConnection"];
            if (!string.IsNullOrEmpty(eventBusConnection))
            {
                hcBuilder.AddRabbitMQ(
                    $"amqp://{eventBusConnection}",
                    name: $"{serviceName}-rabbitmqbus-check",
                    tags: new string[] { "rabbitmqbus", "eventbus" });
            }

            return hcBuilder;
        }

        /// <summary>
        /// Adds Redis health check to the health checks builder.
        /// </summary>
        /// <param name="hcBuilder">The health checks builder</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="serviceName">The name of the service for identification</param>
        /// <returns>The health checks builder for chaining</returns>
        public static IHealthChecksBuilder AddRedisHealthCheck(
            this IHealthChecksBuilder hcBuilder,
            IConfiguration configuration,
            string serviceName = "Service")
        {
            var redisConnection = configuration.GetSection("RedisConnection").Value;
            if (!string.IsNullOrEmpty(redisConnection))
            {
                hcBuilder.AddRedis(
                    redisConnection,
                    name: $"{serviceName}-redis-check",
                    tags: new string[] { "redis", "cache" });
            }

            return hcBuilder;
        }
    }
}
