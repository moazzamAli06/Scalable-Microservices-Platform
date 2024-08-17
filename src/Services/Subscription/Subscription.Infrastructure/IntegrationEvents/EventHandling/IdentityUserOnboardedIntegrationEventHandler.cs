using EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using Subscription.Domain.Entities;
using Subscription.Infrastructure.IntegrationEvents.Events;
using Subscription.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription.Infrastructure.IntegrationEvents.EventHandling
{
    public class IdentityUserOnboardedIntegrationEventHandler : IIntegrationEventHandler<IdentityUserOnboardedIntegrationEvent>
    {
        private readonly ILogger<IdentityUserOnboardedIntegrationEventHandler> _logger;
        private readonly SubscriptionDbContext _context;

        public IdentityUserOnboardedIntegrationEventHandler(
            ILogger<IdentityUserOnboardedIntegrationEventHandler> logger,
            SubscriptionDbContext context)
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
                    await _context.Users.AddAsync(new Domain.Entities.ApplicationUser
                    {
                        Id = new Guid(@event.UserId),
                        Email = @event.Email,
                        CreatedOn = DateTimeOffset.UtcNow,
                        CreatedBy = new Guid(@event.UserId),
                        ModifiedOn = DateTimeOffset.UtcNow
                    });

                    await _context.SaveChangesAsync();

                    if (await _context.SubscriptionPlans.AnyAsync(x => x.Name == @event.SubscriptionPlan))
                    {
                        var subscriptionPlan = await _context.SubscriptionPlans.FirstAsync(x => x.Name == @event.SubscriptionPlan);
                        await _context.UserSubscriptions.AddAsync(new Domain.Entities.UserSubscription
                        {
                            UserId = new Guid(@event.UserId),
                            PlainId = subscriptionPlan.Id
                        });

                        await _context.SaveChangesAsync();
                    }
                    await transation.CommitAsync();
                    _logger.LogInformation("User onboarding eventual consistency complete succesfully.");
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
