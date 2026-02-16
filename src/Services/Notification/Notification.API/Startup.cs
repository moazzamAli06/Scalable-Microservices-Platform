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
using Prometheus;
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
            // Configuring and registering appSettings.json
            services.RegisterAppSettings(Configuration);
            // Configuring database
            services.ConfigureDatabase(Configuration);

            // Configuring Authentication
            services.ConfigureAuthentication(Configuration);

            // Configuring Authorization
            services.ConfigureAuthorization(Configuration);

            // Configuring Redis Server
            services.ConfigureRedisCache(Environment, Configuration);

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

            // Configuring Services
            //services.ConfigureGrpc(Configuration);

            // Configuring HTTP context
            services.AddHttpContextAccessor();

            // Configuring SignalR
            //services.AddSignalR(Environment, Configuration);

            //services.AddGrpc();
            // Configuring Cache
            //services.ConfigureCacheLayer(Environment, Configuration);

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Notificaiton Backend.API", Version = "v1" });
            });

            //// Adding Exception filter
            services.AddControllersWithViews(options =>
                options.Filters.Add<ApiExceptionFilterAttribute>());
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
            eventBus.Subscribe<InvitationRejectedIntegrationEvent, InvitationRejectedIntegrationEventHandler>();
            eventBus.Subscribe<IdentityUserForgotPasswordIntegrationEvent, IdentityUserForgotPasswordIntegrationEventHandler>();
            eventBus.Subscribe<MessageSentIntegrationEvent, MessageSentIntegrationEventHandler>();
            eventBus.Subscribe<AdvisorAssignedEvent, AssignAdvisorIntegrationEventHandler>();
            eventBus.Subscribe<CompanyJoinRequestCreatedIntegrationEvent, CompanyJoinRequestCreatedIntegrationEventHandler>();
            eventBus.Subscribe<CompanyJoinRequestAcceptedIntegrationEvent, CompanyJoinRequestAcceptedIntegrationEventHandler>();
            eventBus.Subscribe<CompanyJoinRequestRejectedIntegrationEvent, CompanyJoinRequestRejectedIntegrationEventHandler>();
            eventBus.Subscribe<CompanyClaimRequestAcceptedIntegrationEvent, CompanyClaimRequestAcceptedIntegrationEventHandler>();
            eventBus.Subscribe<UserDeletedIntegrationEvent, UserDeletedIntegrationEventHandler>();
            eventBus.Subscribe<AdvisorRevokedEvent, AdvisorRevokedIntegrationEventHandler>();
        }
    }
}
