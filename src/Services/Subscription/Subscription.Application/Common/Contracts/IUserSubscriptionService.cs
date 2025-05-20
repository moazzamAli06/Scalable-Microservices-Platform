using Subscription.Application.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription.Application.Common.Contracts
{
    public interface IUserSubscriptionService
    {
        Task<IEnumerable<UserSubscriptionDto>> GetAllUserSubscriptionsAsync();
    }
}
