using Microsoft.AspNetCore.Mvc.Filters;
using Promentum.Shared.Common.Filters;

namespace Notification.API.Filters
{
    /// <summary>
    /// Notification-specific exception filter that inherits from the shared base class.
    /// Can be extended with Notification-specific exception handling if needed.
    /// </summary>
    public class NotificationApiExceptionFilterAttribute : BaseApiExceptionFilterAttribute
    {
        public NotificationApiExceptionFilterAttribute(ILogger<NotificationApiExceptionFilterAttribute> logger) 
            : base(logger)
        {
        }

        // Override specific exception handlers if Notification needs custom behavior
        // For now, we use the base implementation which handles all common exceptions
    }
}

