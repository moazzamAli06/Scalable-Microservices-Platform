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
    public class UpdateUserNameIntegrationEventHandler : IIntegrationEventHandler<UpdateUserNameIntegrationEvent>
    {
        private readonly ILogger<IdentityUserOnboardedIntegrationEventHandler> _logger;
        private readonly NotificationDbContext _context;

        public UpdateUserNameIntegrationEventHandler(
            ILogger<IdentityUserOnboardedIntegrationEventHandler> logger,
            NotificationDbContext context)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task Handle(UpdateUserNameIntegrationEvent @event)
        {
            using (LogContext.PushProperty("IntegrationEventContext", $"{@event.Id}-{AppDomain.CurrentDomain}"))
            {
                using var transation = await _context.Database.BeginTransactionAsync();

                _logger.LogInformation("----- Handling integration event: {IntegrationEventId} at {AppName} - ({@IntegrationEvent})", @event.Id, AppDomain.CurrentDomain, @event);
                try
                {
                    if(@event.UserId != null)
                    {
                        var user = _context.Users.Find(@event.UserId);
                        if(user != null)
                        {
                            user.Name = @event.Name;
                            await _context.SaveChangesAsync();
                        }
                    }

                    await transation.CommitAsync();
                    _logger.LogInformation("User name updated eventual consistency complete.");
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
