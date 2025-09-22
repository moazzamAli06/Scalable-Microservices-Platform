using Microsoft.OpenApi.Models;
using Subscription.Infrastructure.Extensions;
using Promentum.Shared.Extensions;
using Microsoft.AspNetCore.Mvc;
using Subscription.API.Filters;
using Subscription.Persistence.Seeds;
using EventBus.Abstractions;
using Subscription.Infrastructure.IntegrationEvents.Events;
using Subscription.Infrastructure.IntegrationEvents.EventHandling;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;
using Subscription.Application.Common.Mapping;
using Promentum.Shared.Common.Contract;
using AutoMapper;
using Subscription.Application.Common.Contracts;
namespace Subscription.API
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
			services.AddStandardMicroserviceConfiguration<Subscription.Persistence.SubscriptionDbContext>(
				Configuration,
				Environment,
				new MicroserviceConfigurationOptions
				{
					SwaggerTitle = "Subscription Backend API",
					SwaggerDescription = "The Subscription Microservice HTTP API. This is a Data-Driven/CRUD microservice",
					AutoMapperAssemblies = new[] { typeof(AutoMapperProfile).Assembly },
                    ConfigureAuthentication = true,
                    ConfigureAuthorization = true,
                    ConfigureDatabase = true,
                    ConfigureCors = true,
                    ConfigureHealthChecks = true,
                    ConfigureEventBus = true,
                    ConfigureAutoMapper = true,
                    ConfigureSwagger = true,
                    ConfigureRedisCache = true,
                    IncludeJwtSettings = true
                });

			// Service-specific configurations
			services.AddIntegrationServices(Configuration);
			
			// Seeding data
			services.CheckAndSeedData(Program.IsStartedWithMain);

			// Configuring services
			services.ConfigureService();

			// Configuring HTTP context
			services.AddHttpContextAccessor();

			services.AddHostedService<CacheSubscriptionData>();

			// Adding Exception filter using shared base class
			services.AddControllersWithViews(options =>
				options.Filters.Add<SubscriptionApiExceptionFilterAttribute>());
		}

		public void Configure(IApplicationBuilder app)
		{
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
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Subscription.API v1"));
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
        }
    }

    public class CacheSubscriptionData : IHostedService
    {
        private readonly IMapper _mapper;
        private readonly ISubscriptionPlanCacheService _redisCacheService;
        private readonly IServiceProvider _serviceProvider;
        public CacheSubscriptionData(
            IServiceProvider serviceProvider,
            IMapper mapper,
            ISubscriptionPlanCacheService redisCacheService)
        {
            _serviceProvider = serviceProvider;
            _mapper = mapper;
            _redisCacheService = redisCacheService;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var subscriptionPlanService = scope.ServiceProvider.GetRequiredService<ISubscriptionPlanService>();

                // Call the required method in ISubscriptionPlanCacheService
                var subscriptionPlans = await subscriptionPlanService.GetSubscriptionPlansAsync();

                if (subscriptionPlans is not null)
                {
                    var plans = _mapper.Map<IEnumerable<Promentum.Shared.utility.SubscriptionPlanDto>>(subscriptionPlans);
                    // Save users to Redis cache
                    await _redisCacheService.SaveAllSubscriptionPlansAsync(plans);
                }

                var userSubscriptionService = scope.ServiceProvider.GetRequiredService<IUserSubscriptionService>();
                // Call the required method in ISubscriptionPlanCacheService
                var userSubscriptions= await userSubscriptionService.GetAllUserSubscriptionsAsync();

                if (userSubscriptions is not null)
                {
                    var usersubs = _mapper.Map<IEnumerable<Promentum.Shared.utility.UserSubscriptionDto>>(userSubscriptions);
                    // Save users to Redis cache
                    await _redisCacheService.SaveAllUserSubscriptionAsync(usersubs);
                }

            }

        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
