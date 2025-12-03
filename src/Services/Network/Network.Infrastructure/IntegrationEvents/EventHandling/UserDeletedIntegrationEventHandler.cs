using EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using Network.Infrastructure.IntegrationEvents.Events;
using Network.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Network.Infrastructure.IntegrationEvents.EventHandling
{
    public class UserDeletedIntegrationEventHandler : IIntegrationEventHandler<UserDeletedIntegrationEvent>
    {
        private readonly ILogger<UserDeletedIntegrationEventHandler> _logger;
        private readonly NetworkDbContext _context;

        public UserDeletedIntegrationEventHandler(
            ILogger<UserDeletedIntegrationEventHandler> logger,
            NetworkDbContext context)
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
                        // Delete user and all related data
                        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
                        if (user != null)
                        {
                            // Delete related invitation requests
                            var invitationRequests = await _context.InvitationRequests
                                .Where(i => i.SenderId == userId || i.ReceiverId == userId)
                                .ToListAsync();
                            _context.InvitationRequests.RemoveRange(invitationRequests);

                            // Delete related messages
                            var messages = await _context.Messages
                                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                                .ToListAsync();
                            _context.Messages.RemoveRange(messages);

                            // Delete related connects
                            var connects = await _context.Connects
                                .Where(c => c.UserId == userId || c.ConnecetedUserId == userId)
                                .ToListAsync();
                            _context.Connects.RemoveRange(connects);

                            // Delete the user
                            _context.Users.Remove(user);

                            await _context.SaveChangesAsync();
                            await transaction.CommitAsync();
                            _logger.LogInformation("User deleted eventual consistency complete for user: {UserId}", @event.UserId);
                        }
                        else
                        {
                            _logger.LogWarning("User {UserId} not found in Network service", @event.UserId);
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

