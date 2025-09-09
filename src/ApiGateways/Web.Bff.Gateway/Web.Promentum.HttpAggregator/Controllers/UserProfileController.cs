using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Services;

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

        [Route("{userId:guid}")]
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(UserProfileCollection), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserProfileAsync(Guid userId, int pageNumber = 1, int pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var userProfileCollection = await _userManagementApiClient.GetUserProfileAsync(userId.ToString(), pageNumber, pageSize);

            if (userProfileCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(userProfileCollection);
        }

        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(UserProfileCollection), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserCompaniesAsync(Guid userId, int pageNumber = 1, int pageSize = 20)
        {
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var userProfileCollection = await _userManagementApiClient.GetUserCompaniesAsync(userId.ToString(), pageNumber, pageSize);

            if (userProfileCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(userProfileCollection);
        }

        [HttpGet("currentUserId/{currentUserId}/userId/{userId}")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(UserProfileCollection), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserPublicProfileAsync(Guid currentUserId, Guid userId, int pageNumber = 1, int pageSize = 20)
        {
            if (string.IsNullOrWhiteSpace(currentUserId.ToString()) || string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var userProfileCollection = await _userManagementApiClient.GetUserPublicProfileAsync(currentUserId.ToString(),userId.ToString(), pageNumber, pageSize);

            if (userProfileCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(userProfileCollection);
        }

        [HttpGet("simplePublic/currentUserId/{currentUserId}/userId/{userId}")]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(UserProfileCollection), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetSimpleUserProfileInfoAsync(Guid currentUserId, Guid userId)
        {
            if (string.IsNullOrWhiteSpace(currentUserId.ToString()) || string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var userProfileCollection = await _userManagementApiClient.GetSimpleUserProfileInfoAsync(currentUserId.ToString(), userId.ToString());

            if (userProfileCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(userProfileCollection);
        }
    }
}
