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
    public class CompanyJoinRequestAcceptedIntegrationEventHandler : IIntegrationEventHandler<CompanyJoinRequestAcceptedIntegrationEvent>
    {
        private readonly NotificationDbContext _context;
        private readonly ILogger<CompanyJoinRequestAcceptedIntegrationEventHandler> _logger;
        private readonly IHubContext<NotificationHub> _notificationHub;
        private readonly IRedisUserManager _redisCache;

        public CompanyJoinRequestAcceptedIntegrationEventHandler(
            NotificationDbContext context,
            ILogger<CompanyJoinRequestAcceptedIntegrationEventHandler> logger,
            IHubContext<NotificationHub> notificationHub,
            IRedisUserManager redisCache)
        {
            _context = context;
            _logger = logger;
            _notificationHub = notificationHub;
            _redisCache = redisCache;
        }

        public async Task Handle(CompanyJoinRequestAcceptedIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _logger.LogInformation("Handling CompanyJoinRequestAcceptedIntegrationEvent: {IntegrationEventId}", @event.Id);

                    var senderId = Guid.Parse(@event.ApprovedByUserId);
                    var receiverId = Guid.Parse(@event.RequestUserId);
                    var details = string.Format(NetworkConstant.CompanyJoinRequestAcceptedDetails, @event.CompanyName);

                    var notificationEntity = new Notification.Domain.Entities.Notification
                    {
                        SenderId = senderId,
                        ReceiverId = receiverId,
                        Title = NetworkConstant.CompanyJoinRequestAcceptedTitle,
                        Details = details,
                        IsDeleted = false,
                        CreatedOn = DateTime.UtcNow,
                        Type = Notification.Domain.Entities.NotificationType.CompanyJoinAccepted,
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
                        Title = NetworkConstant.CompanyJoinRequestAcceptedTitle,
                        Details = details,
                        IsDeleted = false,
                        CreatedOn = notificationEntity.CreatedOn,
                        Type = Notification.Application.Common.Dtos.NotificationType.CompanyJoinAccepted,
                        CreatedBy = senderId,
                        ModifiedBy = senderId,
                        IsRead = false,
                    });

                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed handling CompanyJoinRequestAcceptedIntegrationEvent");
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
    }
}

