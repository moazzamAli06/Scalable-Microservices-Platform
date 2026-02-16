using EventBus.Abstractions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Notification.Application.Common.Dtos;
using Notification.Domain.Entities;
using Notification.Infrastructure.IntegrationEvents.Events;
using Notification.Infrastructure.Services;
using Notification.Persistence;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Contract;
using Serilog.Context;

namespace Notification.Infrastructure.IntegrationEvents.EventHandling
{
    public class InvitationRejectedIntegrationEventHandler : IIntegrationEventHandler<InvitationRejectedIntegrationEvent>
    {
        private readonly ILogger<InvitationRejectedIntegrationEventHandler> _logger;
        private readonly NotificationDbContext _context;
        private readonly IHubContext<NotificationHub> _notificationHub;
        private readonly IRedisUserManager _redisCache;

        public InvitationRejectedIntegrationEventHandler(
            NotificationDbContext context,
            ILogger<InvitationRejectedIntegrationEventHandler> logger,
            IHubContext<NotificationHub> notificationHub,
            IRedisUserManager redis)
        {
            _context = context;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _notificationHub = notificationHub;
            _redisCache = redis;
        }

        public async Task Handle(InvitationRejectedIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);

                    // Notify the sender (inviter) that the receiver declined: notification goes to SenderId (inviter), from ReceiverId (decliner)
                    var notificationEntity = new Domain.Entities.Notification
                    {
                        SenderId = new Guid(@event.ReceiverId),
                        ReceiverId = new Guid(@event.SenderId),
                        Title = NetworkConstant.InvitationRejected,
                        Details = NetworkConstant.InvitationRejected,
                        IsDeleted = false,
                        CreatedOn = DateTime.UtcNow,
                        Type = Domain.Entities.NotificationType.InviteRejected,
                        CreatedBy = Guid.Empty,
                        ModifiedBy = Guid.Empty,
                        IsRead = false,
                    };

                    await _context.Notifications.AddAsync(notificationEntity);
                    await _context.SaveChangesAsync();

                    var decliner = await _redisCache.GetUserAsync(new Guid(@event.ReceiverId));
                    await _notificationHub.Clients.User(@event.SenderId).SendAsync("ReceiveNotification", new NotificationDto
                    {
                        SenderId = new Guid(@event.ReceiverId),
                        ReceiverId = new Guid(@event.SenderId),
                        SenderName = @event.Name,
                        SenderProfileImageUrl = decliner?.ImageUrl ?? string.Empty,
                        Title = NetworkConstant.InvitationRejected,
                        Details = NetworkConstant.InvitationRejected,
                        IsDeleted = false,
                        CreatedOn = DateTime.UtcNow,
                        Type = Notification.Application.Common.Dtos.NotificationType.InviteRejected,
                        CreatedBy = Guid.Empty,
                        ModifiedBy = Guid.Empty,
                        IsRead = false,
                    });

                    await transaction.CommitAsync();
                    _logger.LogInformation("Invitation rejected notification sent.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error handling InvitationRejectedIntegrationEvent");
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
    }
}
