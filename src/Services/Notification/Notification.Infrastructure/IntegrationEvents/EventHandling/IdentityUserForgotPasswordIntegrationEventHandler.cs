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
using Notification.Infrastructure.IntegrationEvents.Events;

namespace Notification.Infrastructure.IntegrationEvents.EventHandling
{
    public class IdentityUserForgotPasswordIntegrationEventHandler : IIntegrationEventHandler<IdentityUserForgotPasswordIntegrationEvent>
    {
        private readonly ILogger<IdentityUserOnboardedIntegrationEventHandler> _logger;
        private readonly IMailManagerService _emailManagerService;

        public IdentityUserForgotPasswordIntegrationEventHandler(
            ILogger<IdentityUserOnboardedIntegrationEventHandler> logger, IMailManagerService emailManagerService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _emailManagerService = emailManagerService;
        }

        public async Task Handle(IdentityUserForgotPasswordIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {

                _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);
                try
                {
                    await _emailManagerService.SendEmailAsync(new Promentum.Shared.utility.MailRequest { recipientEmail = @event.Email, Body = @event.Content, Subject = "Forgot Password - Promentum" });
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
