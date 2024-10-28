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

namespace UserManagement.Infrastructure.IntegrationEvents.EventHandling
{
    public class IdentityUserOnboardedIntegrationEventHandler : IIntegrationEventHandler<IdentityUserOnboardedIntegrationEvent>
    {
        private readonly ILogger<IdentityUserOnboardedIntegrationEventHandler> _logger;
        private readonly UserManagementDbContext _context;

        public IdentityUserOnboardedIntegrationEventHandler(
            ILogger<IdentityUserOnboardedIntegrationEventHandler> logger,
            UserManagementDbContext context)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task Handle(IdentityUserOnboardedIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);
                try
                {
                    // Add new user
                    var newUser = new Domain.Entities.User
                    {
                        Id = new Guid(@event.UserId),
                        Email = @event.Email,
                        Name = @event.Name,
                        CreatedOn = DateTimeOffset.UtcNow,
                        CreatedBy = new Guid(@event.UserId),
                        ModifiedOn = DateTimeOffset.UtcNow,
                        IsActive = true,
                        ProfileVisibility = Visibility.Anyone
                    };
                    await _context.Users.AddAsync(newUser);
                    await _context.SaveChangesAsync();

                    // Retrieve the group once and store it in a variable
                    var group = await _context.Groups
                        .Where(x => x.Name == @event.SubscriptionPlan)
                        .FirstOrDefaultAsync();

                    if (group != null)
                    {
                        // Add user to the group
                        var userGroup = new UserGroup
                        {
                            GroupId = group.Id,
                            UserId = new Guid(@event.UserId)
                        };
                        await _context.UserGroups.AddAsync(userGroup);
                        await _context.SaveChangesAsync();
                    }

                    // Commit the transaction
                    await transaction.CommitAsync();
                    _logger.LogInformation("User onboard eventual consistency complete.");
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
