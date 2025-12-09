using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using StackExchange.Redis;
using System.Security.Claims;
using System.Text;
using Promentum.Shared.utility;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Settings;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);
// Extract configuration into a separate variable for better readability
var configuration = builder.Configuration;

var options = new ConfigurationOptions();
// Retrieve the Redis connection string from the configuration
if (builder.Environment.IsDevelopment())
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

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect(options));
builder.Services.AddScoped<IDatabase>(provider =>
{
    var connectionMultiplexer = provider.GetRequiredService<IConnectionMultiplexer>();
    return connectionMultiplexer.GetDatabase();
});

builder.Services.AddAuthentication(options =>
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

// Add CROS 

var origins = Environment.GetEnvironmentVariable("AllowSpecificOrigins") ?? "[ 'http://localhost:4200' ]";
if (!string.IsNullOrEmpty(origins))
{
    var allowedOrigins = JsonConvert.DeserializeObject<string[]>(origins);
    builder.Services.AddCors(config =>
        config.AddPolicy("AllowSpecificOrigins",
            p =>
            p.WithOrigins(allowedOrigins)
               //p.AllowAnyOrigin()
               .AllowAnyHeader()
               .AllowAnyMethod()
               .AllowCredentials()
               ));
}

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Translation Backend.API", Version = "v1" });
});

builder.Services.Configure<StorageSettings>(configuration.GetSection("StorageSettings"));
// Configure JSON storage
builder.Services.AddScoped<ITranslationManagerService, DigitalOceanSpaceService>();

var app = builder.Build();

app.UseCors("AllowSpecificOrigins");

// Prometheus HTTP metrics
app.UseHttpMetrics();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Translation.API v1"));
}

app.UseHttpsRedirection();
// Using Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
// Prometheus metrics endpoint
app.MapMetrics("/metrics");

app.Run();