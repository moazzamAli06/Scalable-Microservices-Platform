using EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using Notification.Domain.Entities;
using Notification.Infrastructure.IntegrationEvents.Events;
using Notification.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Infrastructure.IntegrationEvents.EventHandling
{
    public class IdentityUserOnboardedIntegrationEventHandler : IIntegrationEventHandler<IdentityUserOnboardedIntegrationEvent>
    {
        private readonly ILogger<IdentityUserOnboardedIntegrationEventHandler> _logger;
        private readonly NotificationDbContext _context;

        public IdentityUserOnboardedIntegrationEventHandler(
            ILogger<IdentityUserOnboardedIntegrationEventHandler> logger,
            NotificationDbContext context)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task Handle(IdentityUserOnboardedIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transation = await _context.Database.BeginTransactionAsync();

                _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);
                try
                {
                    await _context.Users.AddAsync(new Domain.Entities.User
                    {
                        Id = new Guid(@event.UserId),
                        Name = @event.Name,
                        Email = @event.Email,
                        CreatedOn = DateTimeOffset.UtcNow,
                        CreatedBy = new Guid(@event.UserId),
                        ModifiedOn = DateTimeOffset.UtcNow
                    });

                    await _context.SaveChangesAsync();

                    await transation.CommitAsync();
                    _logger.LogInformation("User onboard eventual consistency complete.");
                }
                catch (Exception ex)
                {
                    await transation.RollbackAsync();
                    throw;
                }
               
            }
        }
    }
}
