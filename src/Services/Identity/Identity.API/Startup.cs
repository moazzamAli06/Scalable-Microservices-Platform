using EventBus.Abstractions;
using HealthChecks.UI.Client;
using Identity.API.Filters;
using Identity.Application.Common.Handlers;
using Identity.Application.Common.Mapping;
using Identity.Infrastructure.Extensions;
using Identity.Infrastructure.IntegrationEvents.EventHandling;
using Identity.Infrastructure.IntegrationEvents.Events;
using Identity.Infrastructure.Services;
using Identity.Persistence.Seeds;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Prometheus;
using Promentum.Shared.Extensions;

namespace Identity.API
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
            // Configuring and registering appSettings.json
            services.RegisterAppSettings(Configuration);

            // Configuring database
            services.ConfigureDatabase(Configuration);

            // Configuring Identity server
            services.ConfigureIdentityServer(Environment, Configuration);

            // Configuring Authentication
            services.ConfigureAuthentication(Configuration);

            // Configuring Authorization
            services.ConfigureAuthorization(Configuration);

            // Configuring Redis Server
            services.ConfigureRedisCache(Environment, Configuration);

            // Configuring CORS policies
            services.ConfigureCorsPolicy(Environment, "AllowSpecificOrigins");

            // Seeding data
            services.CheckAndSeedData(Program.IsStartedWithMain);

            // Configuring API version
            services.ConfigureVersion(ApiVersion.Default, true);

            // Configuring Auto mapper
            services.ConfigureAutoMapper(typeof(AutoMapperProfile));

            services.AddEventBus(Configuration);
            
            // Configuring Integration Services
            services.AddIntegrationServices(Configuration);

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

            //services.AddGrpc();
            // Configuring Cache
            //services.ConfigureCacheLayer(Environment, Configuration);

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Promentum - Auth HTTP API",
                    Version = "v1",
                    Description = "The centralized Microservice HTTP API. This is a Data-Driven/CRUD microservice"
                });
            });

            // Adding Exception filter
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
                app.UseDatabaseErrorPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "IdentityBackend.API v1"));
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

            eventBus.Subscribe<UpdateUserNameIntegrationEvent, UpdateUserNameIntegrationEventHandler>();
            eventBus.Subscribe<UserDeletedIntegrationEvent, UserDeletedIntegrationEventHandler>();
        }
    }
}
