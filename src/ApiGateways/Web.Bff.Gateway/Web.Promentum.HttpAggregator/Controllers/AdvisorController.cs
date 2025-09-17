using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Promentum.Shared.utility;
using System.Net;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Services;
using System.Security.Claims;

namespace Web.Promentum.HttpAggregator.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class AdvisorController : ControllerBase
    {
        private readonly INetworkApiClient _networkApiClient;

        public AdvisorController(INetworkApiClient networkApiClient)
        {
            this._networkApiClient = networkApiClient;
        }

        [HttpGet("entrepreneurs")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<NetworkPagedResponse<ConnectedUser>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAssignedUsersAsync(string? query, int? pageNumber = 1, int? pageSize = 10)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User not authenticated");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetAllAssignedUsersAsync(userId, query, pageNumber, pageSize);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }

        [HttpGet("uncontacted-entrepreneurs")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ConnectedUser>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUncontactedAdvisorUsersAsync()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User not authenticated");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetUncontactedAdvisorUsersAsync(userId);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }

        [HttpGet("assigned-users")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<ConnectedUser>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAssignedUsersBySubscriptionAsync(string? query, SubscriptionType subscriptionType = SubscriptionType.Premium, int pageNumber = 1, int pageSize = 10)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User not authenticated");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetAssignedUsersBasedOnSubscriptionAsync(Guid.Parse(userId), query, subscriptionType, pageNumber, pageSize);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }

    }
}
