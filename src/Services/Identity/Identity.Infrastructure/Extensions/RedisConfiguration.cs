using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Infrastructure.Extensions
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
                var redisConnectionString = configuration.GetSection("RedisConnection").Value ?? "localhost:6379";
                options = ConfigurationOptions.Parse(redisConnectionString);
            }
            else
            {
                Console.WriteLine(@"Redis Host: {0}", System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(configuration.GetSection("Redis:Host").Value)));
                Console.WriteLine(@"Redis Port: {0}", System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(configuration.GetSection("Redis:Port").Value)));
                Console.WriteLine(@"Redis Password: {0}", System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(configuration.GetSection("Redis:Password").Value)));
                options = new ConfigurationOptions
                {
                    EndPoints = { string.Format("{0}:{1}", System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(configuration.GetSection("Redis:Host").Value)), System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(configuration.GetSection("Redis:Port").Value))) },
                    Password = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(configuration.GetSection("Redis:Password").Value)),
                    Ssl = true,
                    SslHost = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(configuration.GetSection("Redis:Host").Value)),
                    AbortOnConnectFail = false,
                    ConnectTimeout = 20000,
                    SyncTimeout = 20000,
                    ConnectRetry = 5,
                    ReconnectRetryPolicy = new ExponentialRetry(5000),
                    ChannelPrefix = RedisChannel.Literal("Promentum")
                };
            }
            

            services.AddSingleton<IConnectionMultiplexer>(sp =>
                ConnectionMultiplexer.Connect(options));
            services.AddScoped<IDatabase>(provider =>
            {
                var connectionMultiplexer = provider.GetRequiredService<IConnectionMultiplexer>();
                return connectionMultiplexer.GetDatabase();
            });
            return services;
        }
    }
}
