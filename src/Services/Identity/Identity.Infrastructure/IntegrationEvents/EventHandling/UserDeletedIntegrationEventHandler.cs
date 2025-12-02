using EventBus.Abstractions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using Identity.Domain.Entities;
using Identity.Infrastructure.IntegrationEvents.Events;
using Identity.Persistence;
using System;
using System.Threading.Tasks;

namespace Identity.Infrastructure.IntegrationEvents.EventHandling
{
    public class UserDeletedIntegrationEventHandler : IIntegrationEventHandler<UserDeletedIntegrationEvent>
    {
        private readonly ILogger<UserDeletedIntegrationEventHandler> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserDeletedIntegrationEventHandler(
            ILogger<UserDeletedIntegrationEventHandler> logger,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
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
                        var user = await _userManager.FindByIdAsync(@event.UserId);
                        if (user != null)
                        {
                            var result = await _userManager.DeleteAsync(user);
                            if (result.Succeeded)
                            {
                                await _context.SaveChangesAsync();
                                await transaction.CommitAsync();
                                _logger.LogInformation("User deleted eventual consistency complete for user: {UserId}", @event.UserId);
                            }
                            else
                            {
                                await transaction.RollbackAsync();
                                _logger.LogError("Failed to delete user {UserId} in Identity service", @event.UserId);
                                throw new Exception($"Failed to delete user: {string.Join(", ", result.Errors)}");
                            }
                        }
                        else
                        {
                            _logger.LogWarning("User {UserId} not found in Identity service", @event.UserId);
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

