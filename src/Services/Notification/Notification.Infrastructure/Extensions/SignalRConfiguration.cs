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
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Notification.Application.Common.Contracts;

namespace Notification.Infrastructure.Extensions
{
    public static class SignalRConfiguration
    {
        public static IServiceCollection AddSignalR(this IServiceCollection services, IWebHostEnvironment hostingEnvironment, IConfiguration configuration)
        {
            var options = new ConfigurationOptions();

            // Retrieve the Redis connection string from the configuration
            if (hostingEnvironment.IsDevelopment())
            {
                var redisConnectionString = configuration.GetSection("RedisConnection").Value ?? "localhost:6379";
                options = ConfigurationOptions.Parse(redisConnectionString);
            }
            else
            {
                options = new ConfigurationOptions
                {

                    Password = configuration.GetSection("Redis:Password").Value,
                    Ssl = true,
                    SslHost = configuration.GetSection("Redis:Host").Value,
                    AbortOnConnectFail = false, // Optional: Prevent the app from crashing if Redis is unavailable
                    ConnectTimeout = 10000,
                    SyncTimeout = 10000,
                    ConnectRetry = 5,
                    ReconnectRetryPolicy = new ExponentialRetry(5000),
                    ChannelPrefix = RedisChannel.Literal("Promentum")
                };
            }
            

            services.AddSignalR()
            .AddStackExchangeRedis(sp => ConnectionMultiplexer.Connect(options));

            services.AddSingleton<IUserConnectionManager, RedisUserConnectionManager>();
            services.AddScoped<INotificationHub, NotificationHub>();

            return services;
        }
    }
}
