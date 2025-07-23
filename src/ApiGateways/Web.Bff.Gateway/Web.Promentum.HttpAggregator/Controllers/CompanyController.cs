using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        [HttpGet("{companyId}")]
        public async Task<IActionResult> GetCompanyUsers(string? searchQuery, string currentUserId, string companyId, int pageNumber = 1, int pageSize = 20, AssociatedUserType userType = AssociatedUserType.All, SortbyOrder sortBy = SortbyOrder.AlphabeticAsc)
        {
            
            var result = await _userManagementApiClient.GetCompanyAssociatedUsersAsync(searchQuery, currentUserId , companyId, pageNumber, pageSize, userType, sortBy);
            return Ok(result);
        }
    }
}
