using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Polly.Extensions.Http;
using Polly;
using Promentum.Shared.Settings;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Web.Promentum.HttpAggregator.Config;
using Web.Promentum.HttpAggregator.Infrastructure;
using Web.Promentum.HttpAggregator.Services;
using Serilog;
using Promentum.Shared.utility;
using Promentum.Shared.Common.Contract;

namespace Web.Promentum.HttpAggregator;

public class Startup
{
    public IConfiguration Configuration { get; }
    public IWebHostEnvironment Environment { get; }
    public Startup(IWebHostEnvironment environment, IConfiguration configuration)
    {
        Environment = environment;
        Configuration = configuration;
    }
    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateLogger();

        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy())
            .AddUrlGroup(new Uri(Configuration["IdentityUrlHC"]), name: "identityapi-check", tags: new string[] { "identityapi" })
            .AddUrlGroup(new Uri(Configuration["UserManagementUrlHC"]), name: "user-managementapi-check", tags: new string[] { "usermanagementapi" })
            .AddUrlGroup(new Uri(Configuration["NetworkUrlHC"]), name: "networkapi-check", tags: new string[] { "networkapi" })
            .AddUrlGroup(new Uri(Configuration["NotificationUrlHC"]), name: "notificationapi-check", tags: new string[] { "notificationapi" })
            .AddUrlGroup(new Uri(Configuration["SubscriptionUrlHC"]), name: "subscriptionapi-check", tags: new string[] { "subscriptionapi" })
            .AddUrlGroup(new Uri(Configuration["ResourceUrlHC"]), name: "resourceapi-check", tags: new string[] { "resourceapi" });

        
        services.AddCustomMvc(Configuration)
            .ConfigureRedisCache(Environment, Configuration)
            .ConfigureAuthentication(Configuration)
            .ConfigureAuthorization(Configuration)
            .AddSwaggerGen()
            .AddApplicationServices();

        services.AddHostedService<CacheUserStartupService>();
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
    {
        var pathBase = Configuration["PATH_BASE"];
        if (!string.IsNullOrEmpty(pathBase))
        {
            loggerFactory.CreateLogger<Startup>().LogDebug("Using PATH BASE '{pathBase}'", pathBase);
            app.UsePathBase(pathBase);
        }

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseHttpsRedirection();

        app.UseSwagger().UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            c.RoutePrefix = string.Empty; // Sets Swagger UI at the app's root
        });

        app.UseRouting();
        app.UseCors("CorsPolicy");
        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapDefaultControllerRoute();
            endpoints.MapControllers();
            endpoints.MapHealthChecks("/hc", new HealthCheckOptions()
            {
                Predicate = _ => true,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });
            endpoints.MapHealthChecks("/liveness", new HealthCheckOptions
            {
                Predicate = r => r.Name.Contains("self")
            });
        });
    }
}


public static class ServiceCollectionExtensions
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
        });
        return services;
    }
    public static IServiceCollection ConfigureAuthorization(this IServiceCollection services, IConfiguration configuration)
    {

        // Deserialize JSON to RolesPolicies object
        var root = Permission.GetApplicationPermissions();

        // Configure authorization policies based on JSON
        services.AddAuthorization(options =>
        {
            foreach (var item in root)
            {
                foreach (var permission in item.Permissions)
                {
                    options.AddPolicy($"{item.Module}.{permission}", policy =>
                    {
                        policy.RequireClaim("permission", $"{item.Module}.{permission}");
                    });
                }

            }
        });

        return services;
    }
    public static IServiceCollection AddCustomMvc(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions();
        services.Configure<UrlsConfig>(configuration.GetSection("urls"));

        services.AddControllers()
                .AddJsonOptions(options => options.JsonSerializerOptions.WriteIndented = true);
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy",
                builder => builder
                .SetIsOriginAllowed((host) => true)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials());
        });

        return services;
    }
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

        services.AddSingleton<IRedisUserManager, RedisCacheService>();
        services.AddSingleton<ISignalrRedisCacheService, RedisCacheService>();

        return services;
    }
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        //register delegating handlers
        services.AddTransient<HttpClientAuthorizationDelegatingHandler>();
        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddHttpClient<INetworkApiClient, NetworkApiClient>()
            .AddPolicyHandler(PolicyHelper.GetRetryPolicy())
            //.AddPolicyHandler(PolicyHelper.GetCircuitBreakerPolicy())
            .AddHttpMessageHandler<HttpClientAuthorizationDelegatingHandler>();

        ////register http services

        services.AddHttpClient<IUserManagementApiClient, UserManagementApiClient>()
            .AddPolicyHandler(PolicyHelper.GetRetryPolicy())
            //.AddPolicyHandler(PolicyHelper.GetCircuitBreakerPolicy())
            .AddHttpMessageHandler<HttpClientAuthorizationDelegatingHandler>();

        services.AddHttpClient<IAppDataService, AppDataService>()
            .AddPolicyHandler(PolicyHelper.GetRetryPolicy());
        //.AddPolicyHandler(PolicyHelper.GetCircuitBreakerPolicy());

        services.AddHttpClient<INotificationApiClient, NotificationApiClient>()
            .AddPolicyHandler(PolicyHelper.GetRetryPolicy())
            //.AddPolicyHandler(PolicyHelper.GetCircuitBreakerPolicy())
            .AddHttpMessageHandler<HttpClientAuthorizationDelegatingHandler>();

        return services;
    }
}
public static class PolicyHelper
{
    // Retry Policy with exponential backoff
    public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                (exception, timeSpan, retryCount, context) =>
                {
                    Log.Warning("Retry {RetryCount} encountered an error: {Exception}", retryCount, exception.Exception.Message);
                });
    }

    // Circuit Breaker Policy
    public static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(2, TimeSpan.FromMinutes(1),
                onBreak: (outcome, timespan) =>
                {
                    Log.Warning("Circuit breaker triggered for {Duration} due to {Exception}", timespan, outcome.Exception.Message);
                },
                onReset: () => Log.Information("Circuit breaker reset"),
                onHalfOpen: () => Log.Information("Circuit breaker is half-open"));
    }
}

public class CacheUserStartupService : IHostedService
{
    private readonly IAppDataService _appDataService;
    private readonly IRedisUserManager _redisCacheService;

    public CacheUserStartupService(IAppDataService appDataService, IRedisUserManager redisCacheService)
    {
        _appDataService = appDataService;
        _redisCacheService = redisCacheService;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        // Fetch users from the UserManagement service
        var users = await _appDataService.GetUsersAsync();

        // Save users to Redis cache
        await _redisCacheService.SaveAllUsersAsync(users.Data.ToList());
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}