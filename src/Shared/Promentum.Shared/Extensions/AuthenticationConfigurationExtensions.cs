using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Extensions
{
    /// <summary>
    /// Extension methods for configuring authentication across microservices.
    /// Provides a standardized way to set up JWT Bearer authentication.
    /// </summary>
    public static class AuthenticationConfigurationExtensions
    {
        /// <summary>
        /// Configures JWT Bearer authentication for microservices.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var list = configuration.GetSection("JwtSettings:Audience").Get<string[]>();
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:SecurityKey"]!)),
                    ValidAudiences = configuration.GetSection("JwtSettings:Audience").Get<string[]>(),
                    ValidateAudience = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        try
                        {
                            var connectionMultiplexer = context.HttpContext.RequestServices.GetRequiredService<StackExchange.Redis.IConnectionMultiplexer>();
                            var redis = connectionMultiplexer.GetDatabase();
                            var userClaims = context.Principal.Claims;
                            var sessionId = userClaims.FirstOrDefault(c => c.Type == ClaimTypes.Sid)?.Value;
                            var userId = userClaims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

                            if (sessionId == null || userId == null)
                            {
                                context.Fail("Missing session information.");
                                return;
                            }

                            // Validate session ID against Redis cache
                            var cachedUserId = redis.StringGet(sessionId);
                            if (cachedUserId != userId)
                            {
                                context.Fail("Invalid session or user mismatch.");
                            }
                        }
                        catch (Exception ex)
                        {
                            // Log the exception but don't fail authentication if Redis is not available
                            var logger = context.HttpContext.RequestServices.GetService<Microsoft.Extensions.Logging.ILogger<JwtBearerHandler>>();
                            logger?.LogWarning(ex, "Failed to validate session against Redis cache");
                            // Continue with authentication even if Redis validation fails
                        }
                    }
                };
            });
            return services;
        }
    }
}
