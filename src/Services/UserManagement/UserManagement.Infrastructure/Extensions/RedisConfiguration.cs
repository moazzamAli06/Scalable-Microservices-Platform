using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Extensions
{
    public static class RedisConfiguration
    {
        public static IServiceCollection ConfigureRedisCache(this IServiceCollection services,
           IWebHostEnvironment hostingEnvironment,
           IConfiguration configuration)
        {
            // Retrieve the Redis connection string from the configuration
            var redisConnectionString = configuration.GetSection("RedisConnection").Value ?? "localhost:6379";
            services.AddSingleton<IConnectionMultiplexer>(sp =>
                ConnectionMultiplexer.Connect(redisConnectionString));

            // Register IDatabase for dependency injection
            services.AddScoped<IDatabase>(sp => sp.GetRequiredService<IConnectionMultiplexer>().GetDatabase());

            return services;
        }
    }
}
