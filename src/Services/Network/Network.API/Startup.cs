using EventBus.Abstractions;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Network.API.Filters;
using Network.Application.Common.Mapping;
using Network.Infrastructure.Extensions;
using Network.Infrastructure.IntegrationEvents.EventHandling;
using Network.Infrastructure.IntegrationEvents.Events;
using Network.Infrastructure.Services;
using Network.Persistence.Seeds;
using Promentum.Shared.Extensions;

namespace Network.API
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
            services.AddStandardMicroserviceConfiguration<Network.Persistence.NetworkDbContext>(
                Configuration,
                Environment,
                new MicroserviceConfigurationOptions
                {
                    SwaggerTitle = "Network Backend API",
                    SwaggerDescription = "The Network Microservice HTTP API. This is a Data-Driven/CRUD microservice",
                    AutoMapperAssemblies = new[] { typeof(AutoMapperProfile).Assembly },
                    ConfigureDatabase = true,
                    ConfigureSignalR = true,
                    SignalRChannelPrefix = "SignalR",
                    ConfigureCors = true,
                    ConfigureHealthChecks = true,
                    ConfigureEventBus = true,
                    ConfigureAutoMapper = true,
                    ConfigureSwagger = true,
                    ConfigureAuthentication = true,
                    ConfigureAuthorization = true,
                    ConfigureRedisCache = true,
                    IncludeJwtSettings = true
                });

            // Service-specific configurations
            services.AddIntegrationServices(Configuration);
            
            // Register NetworkHub for SignalR
            services.RegisterSignalRHub<Network.Infrastructure.Services.NetworkHub>();
            
            // Seeding data
            services.CheckAndSeedData(Program.IsStartedWithMain);

            // Configuring services
            services.ConfigureService();

            // Configuring HTTP context
            services.AddHttpContextAccessor();

            // Adding Exception filter using shared base class
            services.AddControllersWithViews(options =>
                options.Filters.Add<NetworkApiExceptionFilterAttribute>());
        }

        public void Configure(IApplicationBuilder app)
        {
            // Using CORS policy
            //app.UseCors(PolicyNames.AllowAll);
           


            // Request logging
            app.ConfigureRequestLogging();

            //using (var scope = app.ApplicationServices.CreateScope())
            //{
            //	var seeder = scope.ServiceProvider.GetRequiredService<SeedData>();
            //	seeder.AddClients().GetAwaiter().GetResult();
            //	seeder.AddScopes().GetAwaiter().GetResult();
            //}

            if (Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                //app.UseDatabaseErrorPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Network.API v1"));
            }

            app.UseStaticFiles();

            // Using routing
            app.UseRouting();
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
                endpoints.MapHub<NetworkHub>("/api/networkHub").RequireCors("AllowSpecificOrigins");
            });
            ConfigureEventBus(app);

        }

        private void ConfigureEventBus(IApplicationBuilder app)
        {
            var eventBus = app.ApplicationServices.GetRequiredService<IEventBus>();

            eventBus.Subscribe<IdentityUserOnboardedIntegrationEvent, IdentityUserOnboardedIntegrationEventHandler>();
            eventBus.Subscribe<UpdateUserNameIntegrationEvent, UpdateUserNameIntegrationEventHandler>();
        }
    }
}
