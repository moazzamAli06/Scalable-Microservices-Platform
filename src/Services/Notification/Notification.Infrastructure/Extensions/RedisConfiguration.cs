using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Notification.Application.Common.Contracts;
using Notification.Infrastructure.Services;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using Serilog;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Infrastructure.Extensions
{
    public static class RedisConfiguration
    {
        public static IServiceCollection ConfigureRedisCache(this IServiceCollection services,
           IWebHostEnvironment hostingEnvironment,
           IConfiguration configuration)
        {
            var options = new ConfigurationOptions();

            // Retrieve the Redis connection string from the configuration
            if (hostingEnvironment.IsDevelopment())
            {
                Log.Information("Environment: Development");
                var redisConnectionString = configuration.GetSection("RedisConnection").Value ?? "localhost:6379";
                options = ConfigurationOptions.Parse(redisConnectionString);
            }
            else
            {
                Log.Information("Environment: Production");
                options = new ConfigurationOptions
                {
                    EndPoints = { string.Format("{0}:{1}", configuration.GetSection("Redis:Host").Value, configuration.GetSection("Redis:Port").Value) },
                    Password = configuration.GetSection("Redis:Password").Value,
                    Ssl = true,
                    SslHost = configuration.GetSection("Redis:Host").Value,
                    AbortOnConnectFail = false,
                    ConnectTimeout = 10000,
                    SyncTimeout = 10000,
                    ConnectRetry = 5,
                    ReconnectRetryPolicy = new ExponentialRetry(5000),
                    ChannelPrefix = RedisChannel.Literal("SignalR")
                };
            }


            //services.AddSingleton<IConnectionMultiplexer>(sp =>
            //    ConnectionMultiplexer.Connect(options));
            //services.AddScoped<IDatabase>(provider =>
            //{
            //    var connectionMultiplexer = provider.GetRequiredService<IConnectionMultiplexer>();
            //    return connectionMultiplexer.GetDatabase();
            //});
            //services.AddSignalR()
            //.AddStackExchangeRedis(sp => ConnectionMultiplexer.Connect(options));

            //services.AddSingleton<IUserConnectionManager, RedisUserConnectionManager>();
            //services.AddScoped<NotificationHub>();


            services.AddSingleton<IConnectionMultiplexer>(sp => ConnectionMultiplexer.Connect(options));
            services.AddSignalR()
            .AddStackExchangeRedis(options.ToString());

            services.AddSingleton<ISignalrRedisCacheService, RedisCacheService>();
            services.AddSingleton<IRedisUserManager, RedisCacheService>();
            services.AddScoped<INotificationHub, NotificationHub>();

            return services;
        }
    }
}
