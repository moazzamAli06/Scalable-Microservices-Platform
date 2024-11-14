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
        public async Task<IActionResult> GetUserProfileAsync(Guid userId)
        {
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var userProfileCollection = await _userManagementApiClient.GetUserProfileAsync(userId.ToString());

            if (userProfileCollection == null)
            {
                return BadRequest($"No user found for id {userId}");
            }

            return Ok(userProfileCollection);
        }
    }
}
