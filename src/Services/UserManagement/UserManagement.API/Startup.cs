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

            // Configure standard microservice settings using shared configuration
            services.AddStandardMicroserviceConfiguration<UserManagement.Persistence.UserManagementDbContext>(
                Configuration,
                Environment,
                new MicroserviceConfigurationOptions
                {
                    SwaggerTitle = "UserManagement Backend API",
                    SwaggerDescription = "The UserManagement Microservice HTTP API. This is a Data-Driven/CRUD microservice",
                    AutoMapperAssemblies = new[] { typeof(AutoMapperProfile).Assembly },
                    ConfigureDatabase = true,
                    ConfigureAuthentication = true,
                    ConfigureAuthorization = true,
                    ConfigureRedisCache = true,
                    IncludeJwtSettings = true,
                    ConfigureEventBus = true,
                    ConfigureCors = true,
                    ConfigureHealthChecks = true,
                    ConfigureAutoMapper = true,
                    ConfigureSwagger = true,
                });

            // Service-specific configurations
            services.AddIntegrationServices(Configuration);
            
            // Seeding data
            services.CheckAndSeedData(Program.IsStartedWithMain);

            // Configuring services
            services.ConfigureService();

            // Configuring HTTP context
            services.AddHttpContextAccessor();

            services.AddHostedService<CacheUserStartupService>();

            //// Adding Exception filter
            services.AddControllersWithViews(options =>
                options.Filters.Add<UserManagementApiExceptionFilterAttribute>());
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
                app.UseSwaggerUI(c => 
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "UserManagement Backend.API v1");
                    c.RoutePrefix = "swagger";
                    c.DocumentTitle = "UserManagement API Documentation";
                    c.DefaultModelsExpandDepth(-1);
                    c.DisplayRequestDuration();
                    c.EnableDeepLinking();
                    c.EnableFilter();
                    c.ShowExtensions();
                    c.EnableValidator();
                });
            }

            app.UseStaticFiles();

            // Using routing
            app.UseRouting();

            // Using CORS policy
            //app.UseCors(PolicyNames.AllowAll);
            app.UseCors("AllowSpecificOrigins");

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

                // Call the required method in IUserService
                var userList = await userService.GetUsersAsync();

                if(userList is not null)
                {
                    var users = _mapper.Map<IEnumerable<Promentum.Shared.utility.UserDto>>(userList);
                    // Save users to Redis cache
                    await _redisCacheService.SaveAllUsersAsync(users);
                }
                
            }
            
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
