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
using Notification.Infrastructure.IntegrationEvents.EventHandling;
using Promentum.Shared.Common.Constant;
using Notification.Application.Common.Contracts;

namespace UserManagement.Infrastructure.IntegrationEvents.EventHandling
{
    public class AssignAdvisorIntegrationEventHandler : IIntegrationEventHandler<AdvisorAssignedEvent>
    {
        private readonly ILogger<AssignAdvisorIntegrationEventHandler> _logger;
        private readonly IMailManagerService _emailManagerService;
        private readonly NotificationDbContext _context;
        private readonly INotificationHub _notificationHub;

        public AssignAdvisorIntegrationEventHandler(
            ILogger<AssignAdvisorIntegrationEventHandler> logger,
            INotificationHub notificationHub,
            IMailManagerService emailManagerService,
            NotificationDbContext context)
        {
            _emailManagerService = emailManagerService;
            _notificationHub = notificationHub;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task Handle(AdvisorAssignedEvent @event)
        {
            using var transation = await _context.Database.BeginTransactionAsync();

            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {

                _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);
                try
                {

                    var notificationEntity = new Notification.Domain.Entities.Notification
                    {
                        SenderId = new Guid(@event.AdvisorId),
                        ReceiverId = new Guid(@event.UserId),
                        Title = string.Format(GenericNotifications.AdvisorAssignedTitle),
                        Details = string.Format(GenericNotifications.AdvisorAssigned),
                        IsDeleted = false,
                        CreatedOn = DateTime.UtcNow,
                        Type = NotificationType.AdvisorAssigned,
                        CreatedBy = new Guid(@event.UserId),
                        ModifiedBy = Guid.Empty,
                        IsRead = false,
                    };

                    await _context.Notifications.AddAsync(notificationEntity);

                    await _context.SaveChangesAsync();

                    await _notificationHub.SendNotificationToUser(@event.UserId, new Notification.Application.Common.Dtos.NotificationDto
                    {
                        Id = Guid.NewGuid(),
                        SenderId = new Guid(@event.AdvisorId),
                        ReceiverId = new Guid(@event.UserId),
                        Title = string.Format(GenericNotifications.AdvisorAssignedTitle),
                        Details = string.Format(GenericNotifications.AdvisorAssigned),
                        IsDeleted = false,
                        CreatedOn = DateTime.UtcNow,
                        Type = Notification.Application.Common.Dtos.NotificationType.AdvisorAssigned,
                        CreatedBy = Guid.Empty,
                        ModifiedBy = Guid.Empty,
                        IsRead = false,
                    });
                    await transation.CommitAsync();
                    //await _emailManagerService.SendEmailAsync(new Promentum.Shared.utility.MailRequest { recipientEmail = @event.Email, Body = @event.Content, Subject = GenericNotifications.WelcomeGreeting });
                    _logger.LogInformation("User onboard eventual consistency complete.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message);
                    await transation.RollbackAsync();
                    throw;
                }

            }
        }
    }
}
