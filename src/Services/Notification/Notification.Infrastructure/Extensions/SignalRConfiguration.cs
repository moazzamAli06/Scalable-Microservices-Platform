using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Promentum.SignalR;
using Microsoft.AspNetCore.SignalR.StackExchangeRedis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StackExchange.Redis;
using Microsoft.AspNetCore.SignalR;
using Notification.Infrastructure.Services;

namespace Notification.Infrastructure.Extensions
{
    public static class SignalRConfiguration
    {
        public static IServiceCollection AddSignalR(this IServiceCollection services, IConfiguration configuration)
        {
            // Retrieve the Redis connection string from the configuration
            var redisConnectionString = configuration.GetSection("RedisConnection").Value ?? "localhost:6379";

            // Validate that the Redis connection string is provided
            if (string.IsNullOrEmpty(redisConnectionString))
            {
                throw new InvalidOperationException("Redis connection string is not configured properly.");
            }

            // Register IConnectionMultiplexer as a singleton
            services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnectionString));

            services.AddSignalR()
            .AddStackExchangeRedis(redisConnectionString, options =>
            {
                options.Configuration.ChannelPrefix = RedisChannel.Literal("Promentum");
                options.Configuration.AbortOnConnectFail = false; // Optional: Prevent the app from crashing if Redis is unavailable
            });

            services.AddSingleton<IUserConnectionManager, RedisUserConnectionManager>();
            services.AddScoped<NotificationHub>();

            return services;
        }
    }
}
