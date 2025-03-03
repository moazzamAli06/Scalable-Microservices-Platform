using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Subscription.Application.Common.Contracts;
using Subscription.Application.Common.Dtos;
using Subscription.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription.Infrastructure.Services
{
    public class UserSubscriptionService : IUserSubscriptionService
    {
        private readonly SubscriptionDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<SubscriptionPlanService> _logger;

        public UserSubscriptionService(SubscriptionDbContext context, IMapper mapper, ILogger<SubscriptionPlanService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<UserSubscriptionDto>> GetAllUserSubscriptionsAsync()
        {
            try
            {
                _logger.LogInformation("Going to get all application user subscriptions.");

                var userSubscriptions = await _context.UserSubscriptions.ToListAsync();
                return _mapper.Map<IEnumerable<UserSubscriptionDto>>(userSubscriptions);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex}");
                throw;
            }
        }
    }
}
