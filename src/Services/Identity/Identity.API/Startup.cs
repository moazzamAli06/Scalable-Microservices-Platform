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
            // Configure standard microservice settings using shared configuration
            services.AddStandardMicroserviceConfiguration<Identity.Persistence.ApplicationDbContext>(
                Configuration,
                Environment,
                new MicroserviceConfigurationOptions
                {
                    SwaggerTitle = "Promentum - Auth HTTP API",
                    SwaggerDescription = "The centralized Microservice HTTP API. This is a Data-Driven/CRUD microservice",
                    AutoMapperAssemblies = new[] { typeof(AutoMapperProfile).Assembly },
                    ConfigureAuthentication = true,
                    ConfigureAuthorization = true,
                    ConfigureDatabase = true,
                    IncludeJwtSettings = true,
                    ConfigureEventBus = true,
                    ConfigureCors = true,
                    ConfigureHealthChecks = true,
                    ConfigureRedisCache = true,
                    ConfigureAutoMapper = true,
                    ConfigureSwagger = true
                });

            // Identity-specific configurations
            services.ConfigureIdentityServer(Environment, Configuration);
            
            // Seeding data
            services.CheckAndSeedData(Program.IsStartedWithMain);

            // Configuring Integration Services
            services.AddIntegrationServices(Configuration);

            // Register Identity-specific EventBus handlers
            services.AddTransient<UpdateUserNameIntegrationEventHandler>();

            // Configuring services
            services.ConfigureService();

            // Configuring HTTP context
            services.AddHttpContextAccessor();

            // Adding Exception filter using shared base class
            services.AddControllersWithViews(options =>
                options.Filters.Add<IdentityApiExceptionFilterAttribute>());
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

            eventBus.Subscribe<UpdateUserNameIntegrationEvent, UpdateUserNameIntegrationEventHandler>();
        }
    }
}
