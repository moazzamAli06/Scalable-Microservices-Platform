using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using StackExchange.Redis;

namespace Promentum.Shared.Extensions
{
    /// <summary>
    /// Extension methods for configuring Redis cache across microservices.
    /// Provides a standardized way to set up Redis connection and caching services.
    /// </summary>
    public static class RedisConfigurationExtensions
    {
        /// <summary>
        /// Configures Redis cache for microservices with environment-specific settings.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="environment">The hosting environment</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureRedisCache(
            this IServiceCollection services,
            IWebHostEnvironment environment,
            IConfiguration configuration)
        {
            var options = new ConfigurationOptions();

            // Retrieve the Redis connection string from the configuration
            if (environment.IsDevelopment())
            {
                var redisConnectionString = configuration.GetSection("RedisConnection").Value ?? "localhost:6379";
                options = ConfigurationOptions.Parse(redisConnectionString);
            }
            else
            {
                Console.WriteLine(@"Redis Host: {0}", configuration.GetSection("Redis:Host").Value);
                Console.WriteLine(@"Redis Port: {0}", configuration.GetSection("Redis:Port").Value);
                Console.WriteLine(@"Redis Password: {0}", configuration.GetSection("Redis:Password").Value);
                
                var host = configuration.GetSection("Redis:Host").Value ?? "localhost";
                var port = configuration.GetSection("Redis:Port").Value ?? "6379";
                var password = configuration.GetSection("Redis:Password").Value;
                
                options = new ConfigurationOptions
                {
                    EndPoints = { $"{host}:{port}" },
                    Password = password,
                    Ssl = true,
                    SslHost = host,
                    AbortOnConnectFail = false,
                    ConnectTimeout = 20000,
                    SyncTimeout = 20000,
                    ConnectRetry = 5,
                    ReconnectRetryPolicy = new ExponentialRetry(5000),
                    ChannelPrefix = RedisChannel.Literal("Promentum")
                };
            }

            services.AddSingleton<IConnectionMultiplexer>(sp => ConnectionMultiplexer.Connect(options));
            services.AddSingleton<IRedisCache, RedisCacheService>();
            services.AddSingleton<ISignalrRedisCacheService, RedisCacheService>();
            services.AddSingleton<ISubscriptionPlanCacheService, RedisCacheService>();
            services.AddSingleton<IRedisUserManager, RedisCacheService>();
            
            return services;
        }

        /// <summary>
        /// Configures Redis cache with custom configuration options.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="environment">The hosting environment</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="configureOptions">Action to configure Redis options</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureRedisCache(
            this IServiceCollection services,
            IWebHostEnvironment environment,
            IConfiguration configuration,
            Action<ConfigurationOptions> configureOptions)
        {
            var options = new ConfigurationOptions();

            if (environment.IsDevelopment())
            {
                var redisConnectionString = configuration.GetSection("RedisConnection").Value ?? "localhost:6379";
                options = ConfigurationOptions.Parse(redisConnectionString);
            }
            else
            {
                var host = configuration.GetSection("Redis:Host").Value ?? "localhost";
                var port = configuration.GetSection("Redis:Port").Value ?? "6379";
                var password = configuration.GetSection("Redis:Password").Value;
                
                options = new ConfigurationOptions
                {
                    EndPoints = { $"{host}:{port}" },
                    Password = password,
                    Ssl = true,
                    SslHost = host,
                    AbortOnConnectFail = false,
                    ConnectTimeout = 20000,
                    SyncTimeout = 20000,
                    ConnectRetry = 5,
                    ReconnectRetryPolicy = new ExponentialRetry(5000),
                    ChannelPrefix = RedisChannel.Literal("Promentum")
                };
            }

            // Apply custom configuration
            configureOptions(options);

            services.AddSingleton<IConnectionMultiplexer>(sp => ConnectionMultiplexer.Connect(options));
            services.AddSingleton<IRedisCache, RedisCacheService>();
            services.AddSingleton<ISignalrRedisCacheService, RedisCacheService>();
            services.AddSingleton<ISubscriptionPlanCacheService, RedisCacheService>();
            services.AddSingleton<IRedisUserManager, RedisCacheService>();
            
            return services;
        }
    }
}
