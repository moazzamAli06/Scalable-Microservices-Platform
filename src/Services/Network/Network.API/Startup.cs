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
            //services.ConfigureCorsPolicy(Configuration, "AllowAllOrigins");

            services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigins", builder =>
                {
                    builder.WithOrigins("http://localhost:4200") // Frontend URL
                           .AllowAnyHeader()
                           .AllowAnyMethod()
                           .AllowCredentials(); // Required for SignalR
                });
            });

            services.AddEventBus(Configuration);

            services.AddIntegrationServices(Configuration);
            // Seeding data
            //services.CheckAndSeedData(Program.IsStartedWithMain);

            // Configuring API version
            services.ConfigureVersion(ApiVersion.Default, true);

            // Configuring Auto mapper
            services.ConfigureAutoMapper(typeof(AutoMapperProfile));

            // Configuring MediatR
            //services.AddAndConfigureMediatR();

            // Seeding data
            services.CheckAndSeedData(Program.IsStartedWithMain);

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
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Network Backend.API", Version = "v1" });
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
                
                endpoints.MapHub<NetworkHub>("/api/networkHub").RequireCors("AllowSpecificOrigins");
                endpoints.MapDefaultControllerRoute();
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
