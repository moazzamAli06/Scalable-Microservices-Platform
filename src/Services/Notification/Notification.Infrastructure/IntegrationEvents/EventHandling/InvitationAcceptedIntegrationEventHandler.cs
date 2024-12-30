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
using StackExchange.Redis;

namespace Notification.Infrastructure.IntegrationEvents.EventHandling
{
    public class InvitationAcceptedIntegrationEventHandler : IIntegrationEventHandler<InvitationAcceptedIntegrationEvent>
    {
        private readonly ILogger<InvitationAcceptedIntegrationEventHandler> _logger;
        private readonly IMailManagerService _emailManagerService;
        private readonly NotificationDbContext _context;
        private readonly INotificationHub _notificationHub;
        private readonly IDatabase _redisCache;

        public InvitationAcceptedIntegrationEventHandler(
            NotificationDbContext context,
            ILogger<InvitationAcceptedIntegrationEventHandler> logger, INotificationHub notificationHub, IConnectionMultiplexer redis, IMailManagerService emailManagerService)
        {
            _context = context;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _emailManagerService = emailManagerService;
            _notificationHub = notificationHub;
            _redisCache = redis.GetDatabase();
        }

        public async Task Handle(InvitationAcceptedIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {

                _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);
                try
                {
                    await _notificationHub.SendNotificationToUser(@event.ReceiverId, string.Format(GenericNotifications.InvitationRequestAccepted, @event.Name));

                    await _context.Notifications.AddAsync(new Domain.Entities.Notification
                    {
                        
                        UserId = new Guid(@event.SenderId),
                        Title = string.Format(GenericNotifications.InvitationRequestAccepted, @event.Name),
                        Details = string.Format(GenericNotifications.InvitationRequestAccepted, @event.Name),
                        IsDeleted = false,
                        CreatedOn = DateTime.UtcNow,
                        Type = NotificationType.IniteAccepted,
                        CreatedBy = new Guid(@event.SenderId),
                        ModifiedBy = new Guid(@event.SenderId),
                        IsRead = false,
                    });
                    //await _notificationHub.SendNotificationToUser(@event.SenderId, string.Format(GenericNotifications.InvitationRequestAccepted, @event.Name));
                    //await _emailManagerService.SendEmailAsync(new Promentum.Shared.utility.MailRequest { recipientEmail = @event.Email, Body = @event.Content, Subject = GenericNotifications.WelcomeGreeting });

                    _logger.LogInformation("User connect eventual consistency complete.");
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
