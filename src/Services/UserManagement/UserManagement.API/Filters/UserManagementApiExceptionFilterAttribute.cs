using Microsoft.AspNetCore.Mvc.Filters;
using Promentum.Shared.Common.Filters;

namespace UserManagement.API.Filters
{
    /// <summary>
    /// UserManagement-specific exception filter that inherits from the shared base class.
    /// Can be extended with UserManagement-specific exception handling if needed.
    /// </summary>
    public class UserManagementApiExceptionFilterAttribute : BaseApiExceptionFilterAttribute
    {
        public UserManagementApiExceptionFilterAttribute(ILogger<UserManagementApiExceptionFilterAttribute> logger) 
            : base(logger)
        {
        }

        // Override specific exception handlers if UserManagement needs custom behavior
        // For now, we use the base implementation which handles all common exceptions
    }
}

