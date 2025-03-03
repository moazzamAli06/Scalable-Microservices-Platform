using EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.IntegrationEvents.Events;
using UserManagement.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promentum.Shared.Common.Contract;

namespace UserManagement.Infrastructure.IntegrationEvents.EventHandling
{
    public class AssignAdvisorIntegrationEventHandler : IIntegrationEventHandler<AdvisorAssignedEvent>
    {
        private readonly ILogger<AssignAdvisorIntegrationEventHandler> _logger;
        private readonly UserManagementDbContext _context;
        private readonly IRedisUserManager _redisCache;

        public AssignAdvisorIntegrationEventHandler(
            ILogger<AssignAdvisorIntegrationEventHandler> logger,
            IRedisUserManager redis,
            UserManagementDbContext context)
        {
            _redisCache = redis;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task Handle(AdvisorAssignedEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);
                try
                {
                    _logger.LogInformation($"Going to assign advisor {@event.AdvisorId} to user {@event.UserId}");

                    var user = await _context.Users.FindAsync(new Guid(@event.UserId));
                    if (user == null)
                        throw new KeyNotFoundException("User not found.");

                    user.AdvisorId = new Guid(@event.AdvisorId);

                    await _context.SaveChangesAsync();

                    // Commit the transaction
                    await transaction.CommitAsync();

                    _logger.LogInformation("Going to update cache.");

                    var cachedUser = await _redisCache.GetUserAsync(new Guid(@event.UserId));

                    cachedUser.AdvisorId = new Guid(@event.AdvisorId);

                    await _redisCache.UpdateUserAsync(cachedUser);

                    _logger.LogInformation("Assigning advisor request completed eventualy.");
                }
                catch (Exception ex)
                {
                    // Rollback the transaction
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "An error occurred while onboarding the user.");
                    throw;
                }


            }
        }
    }
}
