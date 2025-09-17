using Microsoft.AspNetCore.Mvc.Filters;
using Promentum.Shared.Common.Filters;

namespace Network.API.Filters
{
    /// <summary>
    /// Network-specific exception filter that inherits from the shared base class.
    /// Can be extended with Network-specific exception handling if needed.
    /// </summary>
    public class NetworkApiExceptionFilterAttribute : BaseApiExceptionFilterAttribute
    {
        public NetworkApiExceptionFilterAttribute(ILogger<NetworkApiExceptionFilterAttribute> logger) 
            : base(logger)
        {
        }

        // Override specific exception handlers if Network needs custom behavior
        // For now, we use the base implementation which handles all common exceptions
    }
}

