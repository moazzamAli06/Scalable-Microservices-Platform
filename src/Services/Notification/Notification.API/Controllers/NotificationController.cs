using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Notification.Application.Common.Contracts;
using Notification.Application.Common.Dtos;
using System.Security.Claims;

namespace Notification.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationController> _logger;

        public NotificationController(INotificationService notificationService, ILogger<NotificationController> logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetNotifications([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest("User not authenticated");
            }
            
            _logger.LogInformation("Fetching notifications");
            var response = await _notificationService.GetNotificationsAsync(userId, pageNumber, pageSize);
            return response != null ? Ok(response) : StatusCode(500, response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetNotificationById(Guid id)
        {
            _logger.LogInformation($"Fetching notification with ID {id}");
            var response = await _notificationService.GetNotificationByIdAsync(id);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotification([FromBody] NotificationDto notificationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Creating new notification");
            var response = await _notificationService.CreateNotificationAsync(notificationDto);
            return response.Success ? CreatedAtAction(nameof(GetNotificationById), new { id = response.Data.Id }, response) : StatusCode(500, response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateNotification(Guid id, [FromBody] NotificationDto notificationDto)
        {
            if (id != notificationDto.Id)
            {
                return BadRequest("Notification ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation($"Updating notification with ID {id}");
            var response = await _notificationService.UpdateNotificationAsync(notificationDto);
            return response.Success ? Ok(response) : NotFound(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteNotification(Guid id)
        {
            _logger.LogInformation($"Deleting notification with ID {id}");
            var response = await _notificationService.DeleteNotificationAsync(id);
            return response.Success ? Ok(response) : NotFound(response);
        }
    }

}
