using EventBus.Abstractions;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Notification.API.Filters;
using Notification.Application.Common.Mapping;
using Notification.Infrastructure.Extensions;
using Notification.Infrastructure.IntegrationEvents.EventHandling;
using Notification.Infrastructure.IntegrationEvents.Events;
using Notification.Infrastructure.Services;
using Notification.Persistence.Seeds;
using Promentum.Shared.Extensions;
using UserManagement.Infrastructure.IntegrationEvents.EventHandling;

namespace Notification.API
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
            services.AddStandardMicroserviceConfiguration<Notification.Persistence.NotificationDbContext>(
                Configuration,
                Environment,
                new MicroserviceConfigurationOptions
                {
                    SwaggerTitle = "Notification Backend API",
                    SwaggerDescription = "The Notification Microservice HTTP API. This is a Data-Driven/CRUD microservice",
                    AutoMapperAssemblies = new[] { typeof(AutoMapperProfile).Assembly },
                    IncludeMailSettings = true,
                    ConfigureSignalR = true,
                    ConfigureDatabase = true,
                    ConfigureCors = true,
                    ConfigureHealthChecks = true,
                    ConfigureEventBus = true,
                    ConfigureAutoMapper = true,
                    ConfigureSwagger = true,
                    ConfigureAuthentication = true,
                    ConfigureAuthorization = true,
                    ConfigureRedisCache = true,
                    SignalRChannelPrefix = "SignalR",
                    IncludeJwtSettings = true
                });

            // Service-specific configurations
            services.AddIntegrationServices(Configuration);

            // Register NotificationHub for SignalR
            services.RegisterSignalRHub<Notification.Infrastructure.Services.NotificationHub>();

            // Seeding data
            services.CheckAndSeedData(Program.IsStartedWithMain);

            // Configuring services
            services.ConfigureService();

            // Configuring HTTP context
            services.AddHttpContextAccessor();

            // Adding Exception filter using shared base class
            services.AddControllersWithViews(options =>
                options.Filters.Add<NotificationApiExceptionFilterAttribute>());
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
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Notification.API v1"));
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

                endpoints.MapDefaultControllerRoute();
                endpoints.MapHub<NotificationHub>("/api/notificationHub").RequireCors("AllowSpecificOrigins");
            });
            ConfigureEventBus(app);

        }

        private void ConfigureEventBus(IApplicationBuilder app)
        {
            var eventBus = app.ApplicationServices.GetRequiredService<IEventBus>();

            eventBus.Subscribe<IdentityUserOnboardedIntegrationEvent, IdentityUserOnboardedIntegrationEventHandler>();
            eventBus.Subscribe<UpdateUserNameIntegrationEvent, UpdateUserNameIntegrationEventHandler>();
            eventBus.Subscribe<IdentityUserWelcomeGreetingIntegrationEvent, IdentityUserWelcomeGreetingIntegrationEventHandler>();
            eventBus.Subscribe<InvitationSentIntegrationEvent, InvitationToConnectIntegrationEventHandler>();
            eventBus.Subscribe<InvitationAcceptedIntegrationEvent, InvitationAcceptedIntegrationEventHandler>();
            eventBus.Subscribe<IdentityUserForgotPasswordIntegrationEvent, IdentityUserForgotPasswordIntegrationEventHandler>();
            eventBus.Subscribe<MessageSentIntegrationEvent, MessageSentIntegrationEventHandler>();
            eventBus.Subscribe<AdvisorAssignedEvent, AssignAdvisorIntegrationEventHandler>();
        }
    }
}
