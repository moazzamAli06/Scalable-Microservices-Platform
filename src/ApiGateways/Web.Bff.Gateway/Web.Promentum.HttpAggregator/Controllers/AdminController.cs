using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Promentum.Shared.utility;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Services;

namespace Web.Promentum.HttpAggregator.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IUserManagementApiClient _userManagementApiClient;
        private readonly INetworkApiClient _networkApiClient;

        public AdminController(IUserManagementApiClient userManagementApiClient, INetworkApiClient networkApiClient)
        {
            _userManagementApiClient = userManagementApiClient;
            _networkApiClient = networkApiClient;
        }

        [HttpGet("users")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UserDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUsers([FromQuery] string? query, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _userManagementApiClient.GetUsersForAdminAsync(query, pageNumber, pageSize);
            if (result == null || result.Data == null)
                return BadRequest(new { message = result?.Message ?? "Failed to retrieve users" });
            return Ok(result);
        }

        [HttpGet("advisors")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAdvisors()
        {
            var result = await _networkApiClient.GetAdvisorsAsync();
            if (result == null || result.Data == null)
                return BadRequest(new { message = result?.Message ?? "Failed to retrieve advisors" });
            return Ok(result);
        }

        /// <summary>
        /// Assigns an advisor to a user. Network service updates its store and publishes AdvisorAssignedEvent;
        /// UserManagement and Notification subscribe and update their records (DB + cache), so both services stay in sync.
        /// </summary>
        [HttpPost("assign-advisor")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> AssignAdvisor([FromBody] AssignAdvisorRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.UserId) || string.IsNullOrEmpty(request.AdvisorId))
                return BadRequest(new { message = "UserId and AdvisorId are required." });
            var result = await _networkApiClient.AssignAdvisorAsync(request.UserId, request.AdvisorId);
            if (!result.Success)
                return BadRequest(new { message = result.Message });
            return Ok(result);
        }

        /// <summary>
        /// Revokes the assigned advisor from a user. Network service updates its store and publishes AdvisorRevokedEvent;
        /// UserManagement subscribes and updates its records (DB + cache), so both Network and UserManagement stay in sync.
        /// </summary>
        [HttpPost("revoke-advisor")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> RevokeAdvisor([FromBody] RevokeAdvisorRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.UserId))
                return BadRequest(new { message = "UserId is required." });
            var result = await _networkApiClient.RevokeAdvisorAsync(request.UserId);
            if (!result.Success)
                return BadRequest(new { message = result.Message });
            return Ok(result);
        }
    }

    public class AssignAdvisorRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string AdvisorId { get; set; } = string.Empty;
    }

    public class RevokeAdvisorRequest
    {
        public string UserId { get; set; } = string.Empty;
    }
}
