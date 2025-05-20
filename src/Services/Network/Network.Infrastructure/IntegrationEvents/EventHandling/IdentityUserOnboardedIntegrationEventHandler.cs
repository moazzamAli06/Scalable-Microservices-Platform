using EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using Network.Domain.Entities;
using Network.Infrastructure.IntegrationEvents.Events;
using Network.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.IntegrationEvents.EventHandling
{
    public class IdentityUserOnboardedIntegrationEventHandler : IIntegrationEventHandler<IdentityUserOnboardedIntegrationEvent>
    {
        private readonly ILogger<IdentityUserOnboardedIntegrationEventHandler> _logger;
        private readonly NetworkDbContext _context;

        public IdentityUserOnboardedIntegrationEventHandler(
            ILogger<IdentityUserOnboardedIntegrationEventHandler> logger,
            NetworkDbContext context)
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
                        Email = @event.Email,
                        Name = @event.Name,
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
