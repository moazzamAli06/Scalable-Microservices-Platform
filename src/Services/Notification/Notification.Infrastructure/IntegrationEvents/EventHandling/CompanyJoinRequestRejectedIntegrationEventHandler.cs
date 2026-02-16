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
using System;
using System.Threading.Tasks;

namespace Notification.Infrastructure.IntegrationEvents.EventHandling
{
    public class CompanyJoinRequestRejectedIntegrationEventHandler : IIntegrationEventHandler<CompanyJoinRequestRejectedIntegrationEvent>
    {
        private readonly NotificationDbContext _context;
        private readonly ILogger<CompanyJoinRequestRejectedIntegrationEventHandler> _logger;
        private readonly IHubContext<NotificationHub> _notificationHub;
        private readonly IRedisUserManager _redisCache;

        public CompanyJoinRequestRejectedIntegrationEventHandler(
            NotificationDbContext context,
            ILogger<CompanyJoinRequestRejectedIntegrationEventHandler> logger,
            IHubContext<NotificationHub> notificationHub,
            IRedisUserManager redisCache)
        {
            _context = context;
            _logger = logger;
            _notificationHub = notificationHub;
            _redisCache = redisCache;
        }

        public async Task Handle(CompanyJoinRequestRejectedIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _logger.LogInformation("Handling CompanyJoinRequestRejectedIntegrationEvent: {IntegrationEventId}", @event.Id);

                    var senderId = Guid.Parse(@event.RejectedByUserId);
                    var receiverId = Guid.Parse(@event.RequestUserId);
                    var details = string.Format(NetworkConstant.CompanyJoinRequestRejectedDetails, @event.CompanyName);

                    var notificationEntity = new Notification.Domain.Entities.Notification
                    {
                        SenderId = senderId,
                        ReceiverId = receiverId,
                        Title = NetworkConstant.CompanyJoinRequestRejectedTitle,
                        Details = details,
                        IsDeleted = false,
                        CreatedOn = DateTime.UtcNow,
                        Type = Notification.Domain.Entities.NotificationType.CompanyJoinRequestRejected,
                        CreatedBy = senderId,
                        ModifiedBy = senderId,
                        IsRead = false,
                    };

                    await _context.Notifications.AddAsync(notificationEntity);
                    await _context.SaveChangesAsync();

                    var sender = await _redisCache.GetUserAsync(senderId);
                    var senderName = sender?.Name ?? @event.RejectedByUserName ?? "Administrator";
                    var senderProfileImage = sender?.ImageUrl ?? string.Empty;

                    await _notificationHub.Clients.User(@event.RequestUserId).SendAsync("ReceiveNotification", new NotificationDto
                    {
                        Id = notificationEntity.Id,
                        SenderId = senderId,
                        ReceiverId = receiverId,
                        SenderName = senderName,
                        SenderProfileImageUrl = senderProfileImage,
                        Title = NetworkConstant.CompanyJoinRequestRejectedTitle,
                        Details = details,
                        IsDeleted = false,
                        CreatedOn = notificationEntity.CreatedOn,
                        Type = Notification.Application.Common.Dtos.NotificationType.CompanyJoinRequestRejected,
                        CreatedBy = senderId,
                        ModifiedBy = senderId,
                        IsRead = false,
                    });

                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed handling CompanyJoinRequestRejectedIntegrationEvent");
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
    }
}
