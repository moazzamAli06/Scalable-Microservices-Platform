using BuildingBlocks.EventBusRabbitMQ;
using EventBusRabbitMQ;
using Notification.Infrastructure.IntegrationEvents;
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

namespace Notification.Infrastructure.Extensions
{
    public static class IntegrationServices
    {
        public static IServiceCollection AddIntegrationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<Func<DbConnection, IIntegrationEventLogService>>(
                sp => (DbConnection c) => new IntegrationEventLogService(c));

            services.AddSingleton<IRabbitMQPersistentConnection>(sp => {
                var logger = sp.GetRequiredService<ILogger<DefaultRabbitMQPersistentConnection>>();

                var factory = new ConnectionFactory()
                {
                    HostName = configuration.GetSection("EventBusConnection").Value,
                    Port = int.Parse(configuration.GetSection("EventBusPort").Value),
                    DispatchConsumersAsync = true
                };

                if (!string.IsNullOrEmpty(configuration.GetSection("EventBusUserName").Value))
                {
                    factory.UserName = configuration.GetSection("EventBusUserName").Value;
                }

                if (!string.IsNullOrEmpty(configuration.GetSection("EventBusPassword").Value))
                {
                    factory.Password = configuration.GetSection("EventBusPassword").Value;
                }

                var retryCount = 5;
                if (!string.IsNullOrEmpty(configuration.GetSection("EventBusRetryCount").Value))
                {
                    retryCount = int.Parse(configuration.GetSection("EventBusRetryCount").Value);
                }

                return new DefaultRabbitMQPersistentConnection(factory, logger, retryCount);
            });

            //if (configuration.GetValue<bool>("AzureServiceBusEnabled"))
            //{
            //    services.AddSingleton<IServiceBusPersisterConnection>(sp => {
            //        var settings = sp.GetRequiredService<IOptions<CatalogSettings>>().Value;
            //        var serviceBusConnection = settings.EventBusConnection;

            //        return new DefaultServiceBusPersisterConnection(serviceBusConnection);
            //    });
            //}
            //else
            //{
                
            //}

            return services;
        }
    }
}
