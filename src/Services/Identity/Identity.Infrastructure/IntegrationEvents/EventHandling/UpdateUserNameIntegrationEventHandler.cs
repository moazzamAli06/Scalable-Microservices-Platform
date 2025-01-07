using EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using Identity.Domain.Entities;
using Identity.Infrastructure.IntegrationEvents.Events;
using Identity.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Infrastructure.IntegrationEvents.EventHandling
{
    public class UpdateUserNameIntegrationEventHandler : IIntegrationEventHandler<UpdateUserNameIntegrationEvent>
    {
        private readonly ILogger<UpdateUserNameIntegrationEventHandler> _logger;
        private readonly ApplicationDbContext _context;

        public UpdateUserNameIntegrationEventHandler(
            ILogger<UpdateUserNameIntegrationEventHandler> logger,
            ApplicationDbContext context)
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
                        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == new Guid(@event.UserId));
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
