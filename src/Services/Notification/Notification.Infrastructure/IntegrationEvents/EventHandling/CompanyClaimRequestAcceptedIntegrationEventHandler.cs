using EventBus.Abstractions;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Notification.Application.Common.Dtos;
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
    public class CompanyClaimRequestAcceptedIntegrationEventHandler : IIntegrationEventHandler<CompanyClaimRequestAcceptedIntegrationEvent>
    {
        private readonly NotificationDbContext _context;
        private readonly ILogger<CompanyClaimRequestAcceptedIntegrationEventHandler> _logger;
        private readonly IHubContext<NotificationHub> _notificationHub;
        private readonly IRedisUserManager _redisCache;

        public CompanyClaimRequestAcceptedIntegrationEventHandler(
            NotificationDbContext context,
            ILogger<CompanyClaimRequestAcceptedIntegrationEventHandler> logger,
            IHubContext<NotificationHub> notificationHub,
            IRedisUserManager redisCache)
        {
            _context = context;
            _logger = logger;
            _notificationHub = notificationHub;
            _redisCache = redisCache;
        }

        public async Task Handle(CompanyClaimRequestAcceptedIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _logger.LogInformation("Handling CompanyClaimRequestAcceptedIntegrationEvent: {IntegrationEventId}", @event.Id);

                    var senderId = Guid.Parse(@event.ApprovedByUserId);
                    var receiverId = Guid.Parse(@event.RequestUserId);
                    var details = string.Format(NetworkConstant.CompanyClaimRequestAcceptedDetails, @event.CompanyName);

                    var notificationEntity = new Notification.Domain.Entities.Notification
                    {
                        SenderId = senderId,
                        ReceiverId = receiverId,
                        Title = NetworkConstant.CompanyClaimRequestAcceptedTitle,
                        Details = details,
                        IsDeleted = false,
                        CreatedOn = DateTime.UtcNow,
                        Type = Notification.Domain.Entities.NotificationType.CompanyClaimAccepted,
                        CreatedBy = senderId,
                        ModifiedBy = senderId,
                        IsRead = false,
                    };

                    await _context.Notifications.AddAsync(notificationEntity);
                    await _context.SaveChangesAsync();

                    var sender = await _redisCache.GetUserAsync(senderId);
                    var senderName = sender?.Name ?? @event.ApprovedByUserName ?? "Administrator";
                    var senderProfileImage = sender?.ImageUrl ?? string.Empty;

                    await _notificationHub.Clients.User(@event.RequestUserId).SendAsync("ReceiveNotification", new NotificationDto
                    {
                        Id = notificationEntity.Id,
                        SenderId = senderId,
                        ReceiverId = receiverId,
                        SenderName = senderName,
                        SenderProfileImageUrl = senderProfileImage,
                        Title = NetworkConstant.CompanyClaimRequestAcceptedTitle,
                        Details = details,
                        IsDeleted = false,
                        CreatedOn = notificationEntity.CreatedOn,
                        Type = Notification.Application.Common.Dtos.NotificationType.CompanyClaimAccepted,
                        CreatedBy = senderId,
                        ModifiedBy = senderId,
                        IsRead = false,
                    });

                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed handling CompanyClaimRequestAcceptedIntegrationEvent");
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
    }
}

