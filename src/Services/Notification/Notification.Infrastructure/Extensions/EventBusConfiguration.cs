using EventBus.Abstractions;
using EventBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Notification.Infrastructure.IntegrationEvents.EventHandling;
using Notification.Infrastructure.IntegrationEvents.Events;
using UserManagement.Infrastructure.IntegrationEvents.EventHandling;

namespace Notification.Infrastructure.Extensions
{
    public static class EventBusConfiguration
    {
        public static IServiceCollection AddEventBus(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IEventBus, BuildingBlocks.EventBusRabbitMQ.EventBusRabbitMQ>(sp => {
                var queueName = configuration["QueueName"];
                var rabbitMQPersistentConnection = sp.GetRequiredService<BuildingBlocks.EventBusRabbitMQ.IRabbitMQPersistentConnection>();
                var logger = sp.GetRequiredService<ILogger<BuildingBlocks.EventBusRabbitMQ.EventBusRabbitMQ>>();
                var eventBusSubcriptionsManager = sp.GetRequiredService<IEventBusSubscriptionsManager>();

                var retryCount = 5;
                if (!string.IsNullOrEmpty(configuration["EventBusRetryCount"]))
                {
                    retryCount = int.Parse(configuration["EventBusRetryCount"]);
                }

                return new BuildingBlocks.EventBusRabbitMQ.EventBusRabbitMQ(rabbitMQPersistentConnection, logger, sp, eventBusSubcriptionsManager, queueName, retryCount);
            });

            services.AddSingleton<IEventBusSubscriptionsManager, InMemoryEventBusSubscriptionsManager>();
            services.AddTransient<IdentityUserOnboardedIntegrationEventHandler>();
            services.AddTransient<IdentityUserWelcomeGreetingIntegrationEventHandler>();
            services.AddTransient<InvitationToConnectIntegrationEventHandler>();
            services.AddTransient<InvitationAcceptedIntegrationEventHandler>();
            services.AddTransient<InvitationRejectedIntegrationEventHandler>();
            services.AddTransient<IdentityUserForgotPasswordIntegrationEventHandler>();
            services.AddTransient<MessageSentIntegrationEventHandler>();
            services.AddTransient<AssignAdvisorIntegrationEventHandler>();
            services.AddTransient<CompanyJoinRequestCreatedIntegrationEventHandler>();
            services.AddTransient<CompanyJoinRequestAcceptedIntegrationEventHandler>();
            services.AddTransient<CompanyJoinRequestRejectedIntegrationEventHandler>();
            services.AddTransient<CompanyClaimRequestAcceptedIntegrationEventHandler>();
            services.AddTransient<UserDeletedIntegrationEventHandler>();
            //services.AddTransient<OrderStatusChangedToAwaitingValidationIntegrationEventHandler>();
            //services.AddTransient<OrderStatusChangedToPaidIntegrationEventHandler>();

            return services;
        }
    }
}
