using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Services;

namespace Web.Promentum.HttpAggregator.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationApiClient _notificaitonApiClient;

        public NotificationController(INotificationApiClient notificationApiClient)
        {
            this._notificaitonApiClient = notificationApiClient;
        }
        [Route("{userId:guid}")]
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<NotificationData>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserNotificationAsync(Guid userId, int? pageNumber = 1, int? pageSize = 10)
        {
            if (string.IsNullOrWhiteSpace(userId.ToString()))
            {
                return BadRequest("Need a valid userId");
            }
            // Get the basket data and build a order draft based on it
            var notificationCollection = await _notificaitonApiClient.GetNotificationAsync(userId.ToString(), pageNumber, pageSize);

            if (notificationCollection == null)
            {
                return BadRequest($"No user notification found for id {userId}");
            }

            return Ok(notificationCollection);
        }
    }
}
