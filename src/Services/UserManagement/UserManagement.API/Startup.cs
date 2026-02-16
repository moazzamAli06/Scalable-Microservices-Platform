using Microsoft.OpenApi.Models;
using UserManagement.Infrastructure.Extensions;
using Promentum.Shared.Extensions;
using Microsoft.AspNetCore.Mvc;
using UserManagement.API.Filters;
using UserManagement.Persistence.Seeds;
using EventBus.Abstractions;
using UserManagement.Infrastructure.IntegrationEvents.Events;
using UserManagement.Infrastructure.IntegrationEvents.EventHandling;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;
using UserManagement.Application.Common.Mapping;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Promentum.Shared.Common.Contract;
using UserManagement.Application.Common.Contracts;
using AutoMapper;
using System;
using Microsoft.EntityFrameworkCore;
using UserManagement.Persistence;
using Prometheus;
namespace UserManagement.API
{
    public class Startup
    {
        public IWebHostEnvironment Environment { get; }
        public IConfiguration Configuration { get; }

        public Startup(IWebHostEnvironment environment, IConfiguration configuration)
        {
            Environment = environment;
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // Register MVC services
            services.AddControllers();
            // Configuring and registering appSettings.json
            services.RegisterAppSettings(Configuration);
            // Configuring database
            services.ConfigureDatabase(Configuration);
            // Configuring Redis Server
            services.ConfigureRedisCache(Environment, Configuration);
            // Configuring Authentication
            services.ConfigureAuthentication(Configuration);

            // Configuring Authorization
            services.ConfigureAuthorization(Configuration);

            // Configuring CORS policies
            services.ConfigureCorsPolicy(Environment, "AllowSpecificOrigins");

            services.AddEventBus(Configuration);

            services.AddIntegrationServices(Configuration);
            // Seeding data
            services.CheckAndSeedData(Program.IsStartedWithMain);

            // Configuring API version
            services.ConfigureVersion(ApiVersion.Default, true);

            // Configuring Auto mapper
            services.ConfigureAutoMapper(typeof(AutoMapperProfile));

            // Configuring MediatR
            //services.AddAndConfigureMediatR();

            // Configuring Health check
            services.ConfigureHealthCheckService(Configuration);

            // Configuring services
            services.ConfigureService();

            // Configuring HTTP context
            services.AddHttpContextAccessor();

            //services.AddGrpc();
            // Configuring Cache
            //services.ConfigureCacheLayer(Environment, Configuration);

            services.AddHostedService<CacheUserStartupService>();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "UserManagement Backend.API", Version = "v1" });
            });

            //// Adding Exception filter
            services.AddControllersWithViews(options =>
                options.Filters.Add<ApiExceptionFilterAttribute>());
        }

        public void Configure(IApplicationBuilder app)
        {
            // Request logging
            app.ConfigureRequestLogging();

            if (Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                //app.UseDatabaseErrorPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "UserManagement Backend.API v1"));
            }

            app.UseStaticFiles();

            // Using routing
            app.UseRouting();

            // Using CORS policy
            //app.UseCors(PolicyNames.AllowAll);
            app.UseCors("AllowSpecificOrigins");

            // Prometheus HTTP metrics
            app.UseHttpMetrics();

            // Using Authentication and Authorization
            app.UseAuthentication();
            app.UseAuthorization();
            // Using Custom logging middleware
            app.ConfigureCustomExceptionMiddleware();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHealthChecks("/hc", new HealthCheckOptions()
                {
                    Predicate = _ => true,
                    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
                });
                // Prometheus metrics endpoint
                endpoints.MapMetrics("/metrics");
                //endpoints.MapGrpcService<UserService>();
                endpoints.MapDefaultControllerRoute();
            });
            ConfigureEventBus(app);

        }

        private void ConfigureEventBus(IApplicationBuilder app)
        {
            var eventBus = app.ApplicationServices.GetRequiredService<IEventBus>();

            eventBus.Subscribe<IdentityUserOnboardedIntegrationEvent, IdentityUserOnboardedIntegrationEventHandler>();
            eventBus.Subscribe<AdvisorAssignedEvent, AssignAdvisorIntegrationEventHandler>();
            eventBus.Subscribe<AdvisorRevokedEvent, AdvisorRevokedIntegrationEventHandler>();
        }
    }

    public class CacheUserStartupService : IHostedService
    {
        private readonly IMapper _mapper;
        private readonly IRedisUserManager _redisCacheService;
        private readonly IServiceProvider _serviceProvider;
        public CacheUserStartupService(
            IServiceProvider serviceProvider,
            IMapper mapper,
            IRedisUserManager redisCacheService)
        {
            _serviceProvider = serviceProvider;
            _mapper = mapper;
            _redisCacheService = redisCacheService;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
                var dbContext = scope.ServiceProvider.GetRequiredService<UserManagementDbContext>();

                // Call the required method in IUserService
                var userList = await userService.GetUsersAsync();

                if(userList is not null)
                {
                    var users = _mapper.Map<IEnumerable<Promentum.Shared.utility.UserDto>>(userList).ToList();
                    var userIds = users.Select(u => u.Id).ToList();
                    
                    // Fetch all default positions in a single query
                    var defaultAssociatedUsers = await dbContext.AssociatedUsers
                        .Include(au => au.Company)
                        .Where(x => userIds.Contains(x.UserId) && x.IsDefault && !x.IsDeleted)
                        .ToListAsync(cancellationToken);
                    
                    // Create a dictionary for quick lookup
                    var defaultPositionMap = defaultAssociatedUsers
                        .Where(au => !string.IsNullOrEmpty(au.Position))
                        .ToDictionary(au => au.UserId, au => new
                        {
                            Position = au.Position,
                            CompanyName = au.Company?.Name,
                            CompanyId = au.CompanyId
                        });
                    
                    // Populate default position information for each user
                    foreach (var user in users)
                    {
                        if (defaultPositionMap.TryGetValue(user.Id, out var defaultInfo))
                        {
                            user.BusinessCompanyPosition = defaultInfo.Position;
                            user.BusinessCompanyName = defaultInfo.CompanyName;
                            user.BusinessCompanyId = defaultInfo.CompanyId;
                        }
                    }
                    
                    // Save users to Redis cache
                    await _redisCacheService.SaveAllUsersAsync(users);
                }
                
            }
            
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
