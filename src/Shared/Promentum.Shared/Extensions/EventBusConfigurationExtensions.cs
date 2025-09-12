using EventBus.Abstractions;
using EventBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Promentum.Shared.Extensions
{
    /// <summary>
    /// Extension methods for configuring EventBus across microservices.
    /// Provides a standardized way to set up RabbitMQ EventBus with integration event handling.
    /// </summary>
    public static class EventBusConfigurationExtensions
    {
        /// <summary>
        /// Configures EventBus with RabbitMQ for microservices.
        /// This method sets up the EventBus infrastructure with RabbitMQ persistent connection.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddEventBus(this IServiceCollection services, IConfiguration configuration)
        {
            // Add RabbitMQ persistent connection
            services.AddSingleton<BuildingBlocks.EventBusRabbitMQ.IRabbitMQPersistentConnection>(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<EventBusRabbitMQ.DefaultRabbitMQPersistentConnection>>();
                var factory = new RabbitMQ.Client.ConnectionFactory()
                {
                    HostName = configuration["EventBusConnection"],
                    DispatchConsumersAsync = true
                };

                if (!string.IsNullOrEmpty(configuration["EventBusUserName"]))
                {
                    factory.UserName = configuration["EventBusUserName"];
                }

                if (!string.IsNullOrEmpty(configuration["EventBusPassword"]))
                {
                    factory.Password = configuration["EventBusPassword"];
                }

                var retryCount = 5;
                if (!string.IsNullOrEmpty(configuration["EventBusRetryCount"]))
                {
                    retryCount = int.Parse(configuration["EventBusRetryCount"]);
                }

                return new EventBusRabbitMQ.DefaultRabbitMQPersistentConnection(factory, logger, retryCount);
            });

            // Add EventBus subscriptions manager
            services.AddSingleton<IEventBusSubscriptionsManager, InMemoryEventBusSubscriptionsManager>();

            // Add EventBus
            services.AddSingleton<IEventBus, BuildingBlocks.EventBusRabbitMQ.EventBusRabbitMQ>(sp =>
            {
                var queueName = configuration["QueueName"];
                var rabbitMQPersistentConnection = sp.GetRequiredService<BuildingBlocks.EventBusRabbitMQ.IRabbitMQPersistentConnection>();
                var logger = sp.GetRequiredService<ILogger<BuildingBlocks.EventBusRabbitMQ.EventBusRabbitMQ>>();
                var eventBusSubscriptionsManager = sp.GetRequiredService<IEventBusSubscriptionsManager>();

                var retryCount = 5;
                if (!string.IsNullOrEmpty(configuration["EventBusRetryCount"]))
                {
                    retryCount = int.Parse(configuration["EventBusRetryCount"]);
                }

                return new BuildingBlocks.EventBusRabbitMQ.EventBusRabbitMQ(
                    rabbitMQPersistentConnection, 
                    logger, 
                    sp, 
                    eventBusSubscriptionsManager, 
                    queueName, 
                    retryCount);
            });

            return services;
        }

        /// <summary>
        /// Configures EventBus with custom event handlers.
        /// This method allows services to register their specific integration event handlers.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <param name="eventHandlers">Action to register event handlers</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddEventBus(
            this IServiceCollection services, 
            IConfiguration configuration,
            Action<IServiceCollection> eventHandlers)
        {
            // Configure basic EventBus
            services.AddEventBus(configuration);

            // Register custom event handlers
            eventHandlers(services);

            return services;
        }
    }
}
