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
using Microsoft.AspNetCore.SignalR;

namespace Notification.Infrastructure.IntegrationEvents.EventHandling
{
    public class InvitationToConnectIntegrationEventHandler : IIntegrationEventHandler<InvitationSentIntegrationEvent>
    {
        private readonly ILogger<InvitationToConnectIntegrationEventHandler> _logger;
        private readonly IMailManagerService _emailManagerService;
        private readonly NotificationDbContext _context;
        private readonly IHubContext<NotificationHub> _notificationHub;
        private readonly IRedisUserManager _redisCache;

        public InvitationToConnectIntegrationEventHandler(
            NotificationDbContext context,
            ILogger<InvitationToConnectIntegrationEventHandler> logger, IHubContext<NotificationHub> notificationHub, IRedisUserManager redis, IMailManagerService emailManagerService)
        {
            _context = context;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _emailManagerService = emailManagerService;
            _notificationHub = notificationHub;
            _redisCache = redis;
        }

        public async Task Handle(InvitationSentIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transation = await _context.Database.BeginTransactionAsync();

                _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);
                try
                {
                    
                    var notificationEntity = new Domain.Entities.Notification
                    {
                        SenderId = new Guid(@event.SenderId),
                        ReceiverId = new Guid(@event.ReceiverId),
                        Title = NetworkConstant.InvitationSentTitle,
                        Details = string.Format(NetworkConstant.InvitationSent, @event.Name),
                        IsDeleted = false,
                        CreatedOn = DateTime.UtcNow,
                        Type = NotificationType.InviteToConnect,
                        CreatedBy = new Guid(@event.SenderId),
                        ModifiedBy = new Guid(@event.SenderId),
                        IsRead = false,
                    };

                    await _context.Notifications.AddAsync(notificationEntity);

                    await _context.SaveChangesAsync();

                    var sender = await _redisCache.GetUserAsync(new Guid(@event.SenderId));

                    await _notificationHub.Clients.User(@event.ReceiverId).SendAsync("ReceiveNotification", new Application.Common.Dtos.NotificationDto
                    {
                        Id = notificationEntity.Id,
                        SenderId = new Guid(@event.SenderId),
                        ReceiverId = new Guid(@event.ReceiverId),
                        SenderName = @event.Name,
                        SenderProfileImageUrl = sender.ImageUrl ?? string.Empty,
                        Title = NetworkConstant.InvitationSentTitle,
                        Details = string.Format(NetworkConstant.InvitationSent, @event.Name),
                        IsDeleted = false,
                        CreatedOn = DateTime.UtcNow,
                        Type = Application.Common.Dtos.NotificationType.InviteToConnect,
                        CreatedBy = new Guid(@event.SenderId),
                        ModifiedBy = new Guid(@event.SenderId),
                        IsRead = false,
                    });

                    await transation.CommitAsync();

                    await _emailManagerService.SendEmailAsync(new Promentum.Shared.utility.MailRequest { recipientEmail = @event.Email, Body = @event.Content, Subject = GenericNotifications.WelcomeGreeting });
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
