using IntegrationEventLogEF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Promentum.Shared.Extensions
{
    /// <summary>
    /// Extension methods for configuring database contexts across microservices.
    /// Provides a standardized way to configure Entity Framework contexts with
    /// PostgreSQL and integration event logging.
    /// </summary>
    public static class DatabaseConfigurationExtensions
    {
        /// <summary>
        /// Configures a database context with PostgreSQL and integration event logging.
        /// </summary>
        /// <typeparam name="TContext">The DbContext type to configure</typeparam>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="connectionStringKey">The configuration key for the connection string (default: "ConnectionString")</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureDatabase<TContext>(
            this IServiceCollection services,
            IConfiguration configuration,
            string connectionStringKey = "ConnectionString")
            where TContext : DbContext
        {
            var connectionString = configuration.GetSection(connectionStringKey).Value;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException($"Connection string not found for key: {connectionStringKey}");
            }

            // Configure the main DbContext
            services.AddDbContext<TContext>(options =>
                options.UseNpgsql(connectionString, sql => 
                    sql.MigrationsAssembly(typeof(TContext).Assembly.FullName)));

            // Configure Integration Event Log Context
            services.AddDbContext<IntegrationEventLogContext>(options =>
            {
                options.UseNpgsql(connectionString, npgsqlOptionsAction: sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(TContext).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 15,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorCodesToAdd: null);
                });
            });

            return services;
        }

        /// <summary>
        /// Configures a database context with custom PostgreSQL options.
        /// </summary>
        /// <typeparam name="TContext">The DbContext type to configure</typeparam>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="configureOptions">Action to configure additional DbContext options</param>
        /// <param name="connectionStringKey">The configuration key for the connection string (default: "ConnectionString")</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureDatabase<TContext>(
            this IServiceCollection services,
            IConfiguration configuration,
            Action<DbContextOptionsBuilder> configureOptions,
            string connectionStringKey = "ConnectionString")
            where TContext : DbContext
        {
            var connectionString = configuration.GetSection(connectionStringKey).Value;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException($"Connection string not found for key: {connectionStringKey}");
            }

            // Configure the main DbContext with custom options
            services.AddDbContext<TContext>(options =>
            {
                options.UseNpgsql(connectionString, sql => 
                    sql.MigrationsAssembly(typeof(TContext).Assembly.FullName));
                
                // Apply custom configuration
                configureOptions(options);
            });

            // Configure Integration Event Log Context
            services.AddDbContext<IntegrationEventLogContext>(options =>
            {
                options.UseNpgsql(connectionString, npgsqlOptionsAction: sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(TContext).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 15,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorCodesToAdd: null);
                });
            });

            return services;
        }
    }
}

