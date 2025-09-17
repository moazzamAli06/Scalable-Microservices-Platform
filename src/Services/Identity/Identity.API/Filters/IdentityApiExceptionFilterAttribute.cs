using Microsoft.AspNetCore.Mvc.Filters;
using Promentum.Shared.Common.Filters;

namespace Identity.API.Filters
{
    /// <summary>
    /// Identity-specific exception filter that inherits from the shared base class.
    /// Can be extended with Identity-specific exception handling if needed.
    /// </summary>
    public class IdentityApiExceptionFilterAttribute : BaseApiExceptionFilterAttribute
    {
        public IdentityApiExceptionFilterAttribute(ILogger<IdentityApiExceptionFilterAttribute> logger) 
            : base(logger)
        {
        }

        // Override specific exception handlers if Identity needs custom behavior
        // For now, we use the base implementation which handles all common exceptions
    }
}

