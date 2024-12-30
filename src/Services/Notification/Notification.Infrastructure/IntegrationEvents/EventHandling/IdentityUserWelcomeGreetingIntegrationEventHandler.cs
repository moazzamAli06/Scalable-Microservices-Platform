using EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using Notification.Domain.Entities;
using Notification.Infrastructure.IntegrationEvents.Events;
using Notification.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promentum.Shared.Common.Contract;
using Notification.Application.Common.Contracts;
using Notification.Infrastructure.Services;
using Promentum.Shared.Common.Constant;

namespace Notification.Infrastructure.IntegrationEvents.EventHandling
{
    public class IdentityUserWelcomeGreetingIntegrationEventHandler : IIntegrationEventHandler<IdentityUserWelcomeGreetingIntegrationEvent>
    {
        private readonly ILogger<IdentityUserWelcomeGreetingIntegrationEventHandler> _logger;
        private readonly IMailManagerService _emailManagerService;
        private readonly INotificationHub _notificationHub;
        
        public IdentityUserWelcomeGreetingIntegrationEventHandler(
            ILogger<IdentityUserWelcomeGreetingIntegrationEventHandler> logger, IMailManagerService emailManagerService, INotificationHub notificationHub)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _emailManagerService = emailManagerService;
            _notificationHub = notificationHub;
        }

        public async Task Handle(IdentityUserWelcomeGreetingIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {

                _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);
                try
                {
                    _notificationHub.SendNotificationToUser(@event.UserId, GenericNotifications.WelcomeGreeting);
                    await _emailManagerService.SendEmailAsync(new Promentum.Shared.utility.MailRequest { recipientEmail = @event.Email, Body = @event.Content, Subject = GenericNotifications.WelcomeGreeting });
                    _logger.LogInformation("User onboard eventual consistency complete.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message);
                    throw;
                }
               
            }
        }
    }
}
