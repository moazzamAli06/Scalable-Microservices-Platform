using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Promentum.Shared.utility;
using System.Net;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Services;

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

        [HttpGet("{userId}/entrepreneurs")]
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<NetworkPagedResponse<ConnectedUser>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAllAssignedUsersAsync(Guid userId, string? query, int? pageNumber = 1, int? pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetAllAssignedUsersAsync(userId.ToString(), query, pageNumber, pageSize);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }

        [HttpGet("{userId}/uncontacted-entrepreneurs")]
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ConnectedUser>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUncontactedAdvisorUsersAsync(Guid userId)
        {
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetUncontactedAdvisorUsersAsync(userId.ToString());

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }

        [HttpGet("{userId}/assigned-users")]
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<ConnectedUser>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetAssignedUsersBySubscriptionAsync(Guid userId, string? query, SubscriptionType subscriptionType = SubscriptionType.Premium, int pageNumber = 1, int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetAssignedUsersBasedOnSubscriptionAsync(userId,query,subscriptionType,pageNumber,pageSize);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }

    }
}
