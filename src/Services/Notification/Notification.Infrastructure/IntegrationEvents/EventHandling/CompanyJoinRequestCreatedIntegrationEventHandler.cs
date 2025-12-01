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
    public class CompanyJoinRequestCreatedIntegrationEventHandler : IIntegrationEventHandler<CompanyJoinRequestCreatedIntegrationEvent>
    {
        private readonly NotificationDbContext _context;
        private readonly ILogger<CompanyJoinRequestCreatedIntegrationEventHandler> _logger;
        private readonly IHubContext<NotificationHub> _notificationHub;
        private readonly IRedisUserManager _redisCache;

        public CompanyJoinRequestCreatedIntegrationEventHandler(
            NotificationDbContext context,
            ILogger<CompanyJoinRequestCreatedIntegrationEventHandler> logger,
            IHubContext<NotificationHub> notificationHub,
            IRedisUserManager redisCache)
        {
            _context = context;
            _logger = logger;
            _notificationHub = notificationHub;
            _redisCache = redisCache;
        }

        public async Task Handle(CompanyJoinRequestCreatedIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _logger.LogInformation("Handling CompanyClaimRequestAcceptedIntegrationEvent: {IntegrationEventId}", @event.Id);

                    var senderId = Guid.Parse(@event.RequestUserId);
                    var receivers = @event.Approvers.ToList();
                    var details = string.Format(NetworkConstant.CompanyJoinRequestCreatedDetails,@event.RequestUserName, @event.CompanyName);

                    var companyId = Guid.Parse(@event.CompanyId);
                    foreach (var receiver in receivers)
                    {
                        var notificationEntity = new Notification.Domain.Entities.Notification
                        {
                            SenderId = senderId,
                            ReceiverId = Guid.Parse(receiver.UserId),
                            Title = NetworkConstant.CompanyJoinRequestCreatedTitle,
                            Details = details,
                            IsDeleted = false,
                            CreatedOn = DateTime.UtcNow,
                            Type = Notification.Domain.Entities.NotificationType.CompanyJoinRequested,
                            RelatedEntityId = companyId,
                            CreatedBy = senderId,
                            IsRead = false,
                        };

                        await _context.Notifications.AddAsync(notificationEntity);
                        await _context.SaveChangesAsync();

                        var sender = await _redisCache.GetUserAsync(senderId);
                        var senderName = sender?.Name ?? string.Empty;
                        var senderProfileImage = sender?.ImageUrl ?? string.Empty;

                        await _notificationHub.Clients.User(receiver.UserId).SendAsync("ReceiveNotification", new NotificationDto
                        {
                            Id = notificationEntity.Id,
                            SenderId = senderId,
                            ReceiverId = Guid.Parse(receiver.UserId),
                            SenderName = senderName,
                            SenderProfileImageUrl = senderProfileImage,
                            Title = NetworkConstant.CompanyJoinRequestCreatedTitle,
                            Details = details,
                            IsDeleted = false,
                            CreatedOn = notificationEntity.CreatedOn,
                            Type = Notification.Application.Common.Dtos.NotificationType.CompanyJoinRequested,
                            RelatedEntityId = companyId,
                            CreatedBy = senderId,
                            ModifiedBy = senderId,
                            IsRead = false,
                        });
                    }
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

