using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Models.Enum;
using Web.Promentum.HttpAggregator.Services;
using Promentum.Shared.utility;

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

        [Route("{userId:guid}")]
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UserProfileData>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserNetowrkAsync(Guid userId, string? query, int? pageNumber = 1, int? pageSize = 10, SortbyOrder orderType = SortbyOrder.AlphabeticAsc, SearchType searchType = SearchType.community)
        {
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetNetworkBasedOnQueryAsync(userId.ToString(), query, pageNumber, pageSize, orderType, searchType);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }

        [Route("{userId:guid}/connectedUsers")]
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<UserProfileData>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetConnectedUsersAsync(Guid userId, string? query, int? pageNumber = 1, int? pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetConnectedUsersAsync(userId.ToString(), query, pageNumber, pageSize);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }

        [Route("{userId:guid}/unconnectedUsers")]
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDto>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUnConnectedUsersAsync(Guid userId, int? pageNumber = 1, int? pageSize = 2)
        {
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var networkCollection = await _networkApiClient.GetUnConnectedUsersAsync(userId.ToString(), pageNumber, pageSize);

            if (networkCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(networkCollection);
        }
    }
}
