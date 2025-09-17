using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using StackExchange.Redis;

namespace Promentum.Shared.Extensions
{
    /// <summary>
    /// Extension methods for configuring SignalR across microservices.
    /// Provides a standardized way to set up SignalR with Redis backplane.
    /// </summary>
    public static class SignalRConfigurationExtensions
    {
        /// <summary>
        /// Configures SignalR for microservices with Redis backplane.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="environment">The hosting environment</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="channelPrefix">The Redis channel prefix for SignalR (default: "Promentum")</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureSignalR(
            this IServiceCollection services,
            IWebHostEnvironment environment,
            IConfiguration configuration,
            string channelPrefix = "Promentum")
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
                    ConnectTimeout = 10000,
                    SyncTimeout = 10000,
                    ConnectRetry = 5,
                    ReconnectRetryPolicy = new ExponentialRetry(5000),
                    ChannelPrefix = RedisChannel.Literal(channelPrefix)
                };
            }

            services.AddSignalR()
                .AddStackExchangeRedis(sp => ConnectionMultiplexer.Connect(options))
                .AddJsonProtocol(options =>
                {
                    options.PayloadSerializerOptions.PropertyNamingPolicy = null;
                });

            services.AddSingleton<ISignalrRedisCacheService, RedisCacheService>();
            
            return services;
        }

        /// <summary>
        /// Configures SignalR with custom Redis configuration options.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="environment">The hosting environment</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="configureOptions">Action to configure Redis options</param>
        /// <param name="channelPrefix">The Redis channel prefix for SignalR (default: "Promentum")</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureSignalR(
            this IServiceCollection services,
            IWebHostEnvironment environment,
            IConfiguration configuration,
            Action<ConfigurationOptions> configureOptions,
            string channelPrefix = "Promentum")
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
                    ConnectTimeout = 10000,
                    SyncTimeout = 10000,
                    ConnectRetry = 5,
                    ReconnectRetryPolicy = new ExponentialRetry(5000),
                    ChannelPrefix = RedisChannel.Literal(channelPrefix)
                };
            }

            // Apply custom configuration
            configureOptions(options);

            services.AddSignalR()
                .AddStackExchangeRedis(sp => ConnectionMultiplexer.Connect(options))
                .AddJsonProtocol(options =>
                {
                    options.PayloadSerializerOptions.PropertyNamingPolicy = null;
                });

            services.AddSingleton<ISignalrRedisCacheService, RedisCacheService>();
            
            return services;
        }

        /// <summary>
        /// Registers a SignalR hub with the service collection.
        /// </summary>
        /// <typeparam name="THub">The hub type</typeparam>
        /// <param name="services">The service collection</param>
        /// <param name="lifetime">The service lifetime (default: Scoped)</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection RegisterSignalRHub<THub>(
            this IServiceCollection services,
            ServiceLifetime lifetime = ServiceLifetime.Scoped)
            where THub : Hub
        {
            services.Add(new ServiceDescriptor(typeof(THub), typeof(THub), lifetime));
            return services;
        }
    }
}

