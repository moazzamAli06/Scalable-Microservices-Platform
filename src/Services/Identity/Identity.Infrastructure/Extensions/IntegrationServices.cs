using BuildingBlocks.EventBusRabbitMQ;
using EventBusRabbitMQ;
using Identity.Infrastructure.IntegrationEvents;
using IntegrationEventLogEF.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Infrastructure.Extensions
{
    public static class IntegrationServices
    {
        public static IServiceCollection AddIntegrationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<Func<DbConnection, IIntegrationEventLogService>>(
                sp => (DbConnection c) => new IntegrationEventLogService(c));

            Console.WriteLine($"RabbitMQ Host Name: {configuration["EventBusConnection"]}");

            services.AddTransient<IIdentityIntegrationEventService, IdentityIntegrationEventService>();

            // Note: EventBus and RabbitMQ connection are now configured by the shared configuration
            // No need to register them here as they're already registered by AddStandardMicroserviceConfiguration

            return services;
        }
    }
}
