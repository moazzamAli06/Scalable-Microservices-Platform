using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.Extensions
{
    public static class AuthenticationConfiguration
    {
        public static IServiceCollection ConfigureAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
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
                    //ValidAudiences = configuration.GetSection("JwtSettings:Audience").Get<string[]>(),
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var redis = context.HttpContext.RequestServices.GetRequiredService<StackExchange.Redis.IDatabase>();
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
                };
                // Allow SignalR to extract token from the query string
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Headers["Authorization"].ToString()?.Replace("Bearer ", "");

                        // If the request is for the SignalR hub endpoint, extract the token
                        //var path = context.HttpContext.Request.Path;
                        //if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/api/networkHub"))
                        //{
                        //    context.Token = accessToken;
                        //}
                        if (!string.IsNullOrEmpty(accessToken) &&
                                context.HttpContext.Request.Path.StartsWithSegments("/api/networkHub"))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            return services;
        }
    }
}
