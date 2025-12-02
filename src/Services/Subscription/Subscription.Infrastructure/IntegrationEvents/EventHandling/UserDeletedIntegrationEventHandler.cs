using EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using Subscription.Infrastructure.IntegrationEvents.Events;
using Subscription.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Subscription.Infrastructure.IntegrationEvents.EventHandling
{
    public class UserDeletedIntegrationEventHandler : IIntegrationEventHandler<UserDeletedIntegrationEvent>
    {
        private readonly ILogger<UserDeletedIntegrationEventHandler> _logger;
        private readonly SubscriptionDbContext _context;

        public UserDeletedIntegrationEventHandler(
            ILogger<UserDeletedIntegrationEventHandler> logger,
            SubscriptionDbContext context)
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
                        // Delete user and all related subscriptions
                        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
                        if (user != null)
                        {
                            // Delete related user subscriptions
                            var userSubscriptions = await _context.UserSubscriptions
                                .Where(us => us.UserId == userId)
                                .ToListAsync();
                            _context.UserSubscriptions.RemoveRange(userSubscriptions);

                            // Delete related invoices
                            var invoices = await _context.Invoices
                                .Where(i => i.UserId == userId)
                                .ToListAsync();
                            _context.Invoices.RemoveRange(invoices);

                            // Delete the user
                            _context.Users.Remove(user);

                            await _context.SaveChangesAsync();
                            await transaction.CommitAsync();
                            _logger.LogInformation("User deleted eventual consistency complete for user: {UserId}", @event.UserId);
                        }
                        else
                        {
                            _logger.LogWarning("User {UserId} not found in Subscription service", @event.UserId);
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

