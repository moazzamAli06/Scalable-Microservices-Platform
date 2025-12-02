using EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using Notification.Infrastructure.IntegrationEvents.Events;
using Notification.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Notification.Infrastructure.IntegrationEvents.EventHandling
{
    public class UserDeletedIntegrationEventHandler : IIntegrationEventHandler<UserDeletedIntegrationEvent>
    {
        private readonly ILogger<UserDeletedIntegrationEventHandler> _logger;
        private readonly NotificationDbContext _context;

        public UserDeletedIntegrationEventHandler(
            ILogger<UserDeletedIntegrationEventHandler> logger,
            NotificationDbContext context)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task Handle(UserDeletedIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);
                try
                {
                    if (!string.IsNullOrEmpty(@event.UserId) && Guid.TryParse(@event.UserId, out var userId))
                    {
                        // Delete user and all related notifications
                        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
                        if (user != null)
                        {
                            // Delete related notifications (where user is sender or receiver)
                            var notifications = await _context.Notifications
                                .Where(n => n.SenderId == userId || n.ReceiverId == userId)
                                .ToListAsync();
                            _context.Notifications.RemoveRange(notifications);

                            // Delete the user
                            _context.Users.Remove(user);

                            await _context.SaveChangesAsync();
                            await transaction.CommitAsync();
                            _logger.LogInformation("User deleted eventual consistency complete for user: {UserId}", @event.UserId);
                        }
                        else
                        {
                            _logger.LogWarning("User {UserId} not found in Notification service", @event.UserId);
                            await transaction.CommitAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Error handling UserDeletedIntegrationEvent for user {UserId}", @event.UserId);
                    throw;
                }
            }
        }
    }
}

