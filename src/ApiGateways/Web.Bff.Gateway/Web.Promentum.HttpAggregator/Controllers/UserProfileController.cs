using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Services;
using System.Security.Claims;

namespace Web.Promentum.HttpAggregator.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserManagementApiClient _userManagementApiClient;

        public UserProfileController(IUserManagementApiClient userManagementApiClient)
        {
            this._userManagementApiClient = userManagementApiClient;
        }

        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(UserProfileCollection), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserProfileAsync(int pageNumber = 1, int pageSize = 10)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User not authenticated");
            }
            // Get the basket data and build a order draft based on it
            var userProfileCollection = await _userManagementApiClient.GetUserProfileAsync(userId, pageNumber, pageSize);

            if (userProfileCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(userProfileCollection);
        }

        [HttpGet("companies")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(UserProfileCollection), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserCompaniesAsync(int pageNumber = 1, int pageSize = 20)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User not authenticated");
            }
            // Get the basket data and build a order draft based on it
            var userProfileCollection = await _userManagementApiClient.GetUserCompaniesAsync(userId, pageNumber, pageSize);

            if (userProfileCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(userProfileCollection);
        }

        [HttpGet("{userId}")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(UserProfileCollection), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserPublicProfileAsync(Guid userId, int pageNumber = 1, int pageSize = 20)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return BadRequest("User not authenticated");
            }
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var userProfileCollection = await _userManagementApiClient.GetUserPublicProfileAsync(currentUserId, userId.ToString(), pageNumber, pageSize);

            if (userProfileCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(userProfileCollection);
        }

        [HttpGet("simple-public-profile/{userId}")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(UserProfileCollection), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetSimpleUserProfileInfoAsync(Guid userId)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return BadRequest("User not authenticated");
            }
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var userProfileCollection = await _userManagementApiClient.GetSimpleUserProfileInfoAsync(currentUserId, userId.ToString());

            if (userProfileCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(userProfileCollection);
        }
    }
}
