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
            services.AddSignalR()
            .AddStackExchangeRedis("connectionString", options =>
            {
                options.Configuration.ChannelPrefix = RedisChannel.Literal("MyApp");
            });

            services.AddSingleton<IUserConnectionManager, RedisUserConnectionManager>();
            services.AddScoped<NotificationHub>();

            return services;
        }
    }
}
