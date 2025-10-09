using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Network.Application.Common.Contracts;
using Network.Application.Common.Dtos;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Network.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;
        private readonly ILogger<MessageController> _logger;

        public MessageController(IMessageService messageService, ILogger<MessageController> logger)
        {
            _messageService = messageService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages(Guid userId, Guid connectedUserId, int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("API call: GetMessages with pageNumber: {PageNumber}, pageSize: {PageSize}", pageNumber, pageSize);

            var result = await _messageService.GetAllMessagesAsync(userId, connectedUserId, pageNumber, pageSize);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetMessage(Guid id)
        {
            _logger.LogInformation("API call: GetMessage with ID: {MessageId}", id);

            var result = await _messageService.GetMessageByIdAsync(id);

            if (!result.Success)
            {
                _logger.LogWarning("GetMessage failed for ID: {MessageId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] MessageDto messageDto)
        {
            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                _logger.LogWarning("API call: GetAllConnectionsByUserId failed - User ID not found in claims");
                return Unauthorized("User ID not found");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: SendMessage failed due to invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: SendMessage");

            messageDto.SenderId = userId;
            var result = await _messageService.SendMessageAsync(messageDto);

            if (!result.Success)
            {
                _logger.LogWarning("SendMessage failed, Reason: {Reason}", result.Message);
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateMessage(Guid id, [FromBody] MessageDto messageDto)
        {
            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                _logger.LogWarning("API call: GetAllConnectionsByUserId failed - User ID not found in claims");
                return Unauthorized("User ID not found");
            }

            if (id != messageDto.Id)
            {
                _logger.LogWarning("API call: UpdateMessage failed due to ID mismatch. Route ID: {RouteId}, DTO ID: {DtoId}", id, messageDto.Id);
                return BadRequest("Message ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: UpdateMessage failed due to invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: UpdateMessage with ID: {MessageId}", id);

            messageDto.SenderId = userId;
            var result = await _messageService.UpdateMessageAsync(messageDto);

            if (!result.Success)
            {
                _logger.LogWarning("UpdateMessage failed for ID: {MessageId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteMessage(Guid id)
        {
            _logger.LogInformation("API call: DeleteMessage with ID: {MessageId}", id);

            var result = await _messageService.DeleteMessageAsync(id);

            if (!result.Success)
            {
                _logger.LogWarning("DeleteMessage failed for ID: {MessageId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpPut("{id:guid}/MarkAsRead")]
        public async Task<IActionResult> MarkMessageAsRead(Guid id)
        {
            _logger.LogInformation("API call: MarkMessageAsRead with ID: {MessageId}", id);

            var result = await _messageService.MarkMessageAsReadAsync(id);

            if (!result.Success)
            {
                _logger.LogWarning("MarkMessageAsRead failed for ID: {MessageId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }
    }
}
