using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Extensions
{
    public static class CorsConfiguration
    {
        public static IServiceCollection ConfigureCorsPolicy(this IServiceCollection services,
            IWebHostEnvironment hostingEnvironment, string policyName)
        {
            var origins = Environment.GetEnvironmentVariable("AllowSpecificOrigins") ?? "[ 'http://localhost:4200' ]";
            if (!string.IsNullOrEmpty(origins))
            {
                var allowedOrigins = JsonConvert.DeserializeObject<string[]>(origins);
                Log.Information("Strict cross origins: {0}", allowedOrigins);
                services.AddCors(config =>
                    config.AddPolicy(policyName,
                        p =>
                        p.WithOrigins(allowedOrigins)
                           //p.AllowAnyOrigin()
                           .AllowAnyHeader()
                           .AllowAnyMethod()
                           .AllowCredentials()
                           ));
            }
            return services;
        }
    }
}
