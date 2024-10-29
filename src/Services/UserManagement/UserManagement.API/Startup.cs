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
            services.ConfigureCorsPolicy(Configuration, "AllowAll");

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

            //services.AddGrpc();
            // Configuring Cache
            //services.ConfigureCacheLayer(Environment, Configuration);

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "UserManagement Backend.API", Version = "v1" });
                // add JWT Authentication
                var securityScheme = new OpenApiSecurityScheme
                {
                    Name = "JWT Authentication",
                    Description = "Enter JWT Bearer token **_only_**",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer", // must be lower case
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference
                    {
                        Id = JwtBearerDefaults.AuthenticationScheme,
                        Type = ReferenceType.SecurityScheme
                    }
                };
                c.AddSecurityDefinition(securityScheme.Reference.Id, securityScheme);
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {securityScheme, new string[] { }}
                });
            });

            //// Adding Exception filter
            services.AddControllersWithViews(options =>
                options.Filters.Add<ApiExceptionFilterAttribute>());
        }

        public void Configure(IApplicationBuilder app)
        {
            // Using CORS policy
            //app.UseCors(PolicyNames.AllowAll);
            app.UseCors("AllowAll");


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
        }
    }
}
