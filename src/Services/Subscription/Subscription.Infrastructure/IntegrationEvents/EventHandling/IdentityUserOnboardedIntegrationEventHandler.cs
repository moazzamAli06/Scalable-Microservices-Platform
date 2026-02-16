using AutoMapper;
using EventBus.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Contract;
using Serilog.Context;
using Subscription.Application.Common.Dtos;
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
        private readonly IMapper _mapper;
        private readonly SubscriptionDbContext _context;
        private readonly ISubscriptionPlanCacheService _redisCache;

        public IdentityUserOnboardedIntegrationEventHandler(
            IMapper mapper,
            ILogger<IdentityUserOnboardedIntegrationEventHandler> logger,
            ISubscriptionPlanCacheService subscriptionPlanCacheService,
            SubscriptionDbContext context)
        {
            _mapper = mapper;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _redisCache = subscriptionPlanCacheService ?? throw new ArgumentNullException(nameof(_redisCache));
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
                        var currentSubscriptionPlan = await _context.SubscriptionPlans.FirstAsync(x => x.Name == Promentum.Shared.Common.Constant.UserRoles.EntrepreneurFree);
                        var requestedSubscriptionPlan = await _context.SubscriptionPlans.FirstAsync(x => x.Name == @event.SubscriptionPlan);

                        if(requestedSubscriptionPlan.Name == Promentum.Shared.Common.Constant.UserRoles.Advisor || requestedSubscriptionPlan.Name == Promentum.Shared.Common.Constant.UserRoles.SuperAdmin)
                        {
                            currentSubscriptionPlan = requestedSubscriptionPlan;
                        }
                        if (@event.SubscriptionPlan == Promentum.Shared.Common.Constant.UserRoles.Advisor ||
                            @event.SubscriptionPlan == Promentum.Shared.Common.Constant.UserRoles.SuperAdmin)
                        {
                            await _context.UserSubscriptions.AddAsync(new Domain.Entities.UserSubscription
                            {
                                UserId = new Guid(@event.UserId),
                                RequestedPlanId = requestedSubscriptionPlan.Id,
                                PlanId = requestedSubscriptionPlan.Id
                            });
                        }
                        else
                        {
                            await _context.UserSubscriptions.AddAsync(new Domain.Entities.UserSubscription
                            {
                                UserId = new Guid(@event.UserId),
                                RequestedPlanId = requestedSubscriptionPlan.Id,
                                PlanId = currentSubscriptionPlan.Id
                            });
                        }


                        await _context.SaveChangesAsync();

                        await _redisCache.SaveUserSubscriptionAsync(_mapper.Map<Promentum.Shared.utility.UserSubscriptionDto>
                                (new UserSubscriptionDto { PlanId = currentSubscriptionPlan.Id, UserId = new Guid(@event.UserId) }));
                    }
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
