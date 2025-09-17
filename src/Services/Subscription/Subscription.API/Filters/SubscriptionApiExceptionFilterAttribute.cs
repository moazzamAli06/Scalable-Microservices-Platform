using Microsoft.AspNetCore.Mvc.Filters;
using Promentum.Shared.Common.Filters;

namespace Subscription.API.Filters
{
    /// <summary>
    /// Subscription-specific exception filter that inherits from the shared base class.
    /// Can be extended with Subscription-specific exception handling if needed.
    /// </summary>
    public class SubscriptionApiExceptionFilterAttribute : BaseApiExceptionFilterAttribute
    {
        public SubscriptionApiExceptionFilterAttribute(ILogger<SubscriptionApiExceptionFilterAttribute> logger) 
            : base(logger)
        {
        }

        // Override specific exception handlers if Subscription needs custom behavior
        // For now, we use the base implementation which handles all common exceptions
    }
}

