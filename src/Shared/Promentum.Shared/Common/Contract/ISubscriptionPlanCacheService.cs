using Promentum.Shared.utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Common.Contract
{
    public interface ISubscriptionPlanCacheService
    {
        Task<IEnumerable<SubscriptionPlanDto>> GetAllSubscriptionPlansAsync();
        Task SaveAllSubscriptionPlansAsync(IEnumerable<SubscriptionPlanDto> subscriptionPlans);
        Task<SubscriptionPlanDto?> GetSubscriptionPlanAsync(Guid planId);
        Task SaveSubscriptionPlanAsync(SubscriptionPlanDto subscriptionPlan);
        Task<bool> DeleteSubscriptionPlanAsync(Guid planId);
        Task<SubscriptionType> GetSubscription(Guid userId);

        Task SaveAllUserSubscriptionAsync(IEnumerable<UserSubscriptionDto> userSubscription);
        Task<List<UserSubscriptionDto>> GetAllUserSubscriptionsAsync();
        Task SaveUserSubscriptionAsync(UserSubscriptionDto userSubscription);
        Task<UserSubscriptionDto?> GetUserSubscriptionAsync(Guid userId);
        Task<bool> DeleteUserSubscriptionAsync(Guid userId);
    }
}
