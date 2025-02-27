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
    public class SubscriptionPlanService : ISubscriptionPlanService
    {
        private readonly SubscriptionDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<SubscriptionPlanService> _logger;

        public SubscriptionPlanService(SubscriptionDbContext context, IMapper mapper, ILogger<SubscriptionPlanService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<IEnumerable<SubscriptionPlanDto>> GetSubscriptionPlansAsync()
        {
            try
            {
                _logger.LogInformation("Going to get all application subscription plans");

                var subscptionPlans = await _context.SubscriptionPlans.ToListAsync();
                return _mapper.Map<IEnumerable<SubscriptionPlanDto>>(subscptionPlans);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex}");
                throw;
            }
        }
    }
}
