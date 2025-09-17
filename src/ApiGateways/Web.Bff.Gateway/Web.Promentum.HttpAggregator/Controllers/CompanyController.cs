using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Models.Enum;
using Web.Promentum.HttpAggregator.Services;
using System.Security.Claims;

namespace Web.Promentum.HttpAggregator.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly IUserManagementApiClient _userManagementApiClient;

        public CompanyController(IUserManagementApiClient userManagementApiClient)
        {
            this._userManagementApiClient = userManagementApiClient;
        }
        [HttpGet("{companyId}")]
        public async Task<IActionResult> GetCompanyUsers(string companyId, string? searchQuery, int pageNumber = 1, int pageSize = 20, AssociatedUserType userType = AssociatedUserType.All, SortbyOrder sortBy = SortbyOrder.AlphabeticAsc)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return BadRequest("User not authenticated");
            }
            
            var result = await _userManagementApiClient.GetCompanyAssociatedUsersAsync(searchQuery, currentUserId, companyId, pageNumber, pageSize, userType, sortBy);
            return Ok(result);
        }
    }
}
