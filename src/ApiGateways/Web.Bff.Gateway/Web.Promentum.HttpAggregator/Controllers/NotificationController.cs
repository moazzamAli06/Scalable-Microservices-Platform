using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Services;
using System.Security.Claims;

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
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<PagedResponse<NotificationData>>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUserNotificationAsync(int? pageNumber = 1, int? pageSize = 10)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User not authenticated");
            }
            // Get the basket data and build a order draft based on it
            var notificationCollection = await _notificaitonApiClient.GetNotificationAsync(userId, pageNumber, pageSize);

            if (notificationCollection == null)
            {
                return BadRequest($"No user notification found for id {userId}");
            }

            return Ok(notificationCollection);
        }
    }
}
