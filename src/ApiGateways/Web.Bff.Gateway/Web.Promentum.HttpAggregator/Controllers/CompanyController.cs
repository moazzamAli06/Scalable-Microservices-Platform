using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Models.Enum;
using Web.Promentum.HttpAggregator.Services;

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
        [HttpGet("{companyId}/manageUsers")]
        public async Task<IActionResult> GetCompanyUsers(string? searchQuery, string currentUserId, string companyId, int pageNumber = 1, int pageSize = 20, AssociatedUserType userType = AssociatedUserType.All, SortbyOrder sortBy = SortbyOrder.AlphabeticAsc)
        {
            
            var result = await _userManagementApiClient.GetCompanyAssociatedUsersAsync(searchQuery, currentUserId , companyId, pageNumber, pageSize, userType, sortBy);
            return Ok(result);
        }
		[HttpGet("{companyId}")]
		public async Task<IActionResult> GetCompanyAsync(string companyId)
		{
			var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
			if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
			{
				return Unauthorized("User ID not found");
			}
			var result = await _userManagementApiClient.GetCompanyAsync(companyId, userId.ToString());
			return Ok(result);
		}
	}
}
