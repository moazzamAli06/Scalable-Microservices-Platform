using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Models.Enum;
using Web.Promentum.HttpAggregator.Services;
using Promentum.Shared.utility;
using System.Security.Claims;

namespace Web.Promentum.HttpAggregator.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class NetworkController : ControllerBase
    {
        private readonly INetworkApiClient _networkApiClient;

        public NetworkController(INetworkApiClient networkApiClient)
        {
            this._networkApiClient = networkApiClient;
        }

        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UserProfileData>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserNetowrkAsync(string? query, int? pageNumber = 1, int? pageSize = 10, SortbyOrder orderType = SortbyOrder.AlphabeticAsc, SearchType searchType = SearchType.community)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User not authenticated");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetNetworkBasedOnQueryAsync(userId, query, pageNumber, pageSize, orderType, searchType);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }

        [Route("connectedUsers")]
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UserProfileData>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetConnectedUsersAsync(string? query, int? pageNumber = 1, int? pageSize = 10)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User not authenticated");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetConnectedUsersAsync(userId, query, pageNumber, pageSize);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }

        [Route("unconnectedUsers")]
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUnConnectedUsersAsync(int? pageNumber = 1, int? pageSize = 2)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User not authenticated");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetUnConnectedUsersAsync(userId, pageNumber, pageSize);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }
    }
}
