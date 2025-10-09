using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Network.Application.Common.Contracts;
using Network.Application.Common.Dtos;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Network.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ConnectController : ControllerBase
    {
        private readonly IConnectService _connectService;
        private readonly ILogger<ConnectController> _logger;

        public ConnectController(IConnectService connectService, ILogger<ConnectController> logger)
        {
            _connectService = connectService;
            _logger = logger;
        }

        [HttpGet("connections")]
        public async Task<IActionResult> GetAllConnectionsByUserId()
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetAllConnectionsByUserId failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: GetAllConnectionsByUserId with userId: {UserId}", userId);

                var result = await _connectService.GetAllConnectionsByUserIdAsync(userId);

                if (!result.Success)
                {
                    _logger.LogWarning("GetAllConnectionsByUserId failed for userId: {UserId}, Reason: {Reason}", userId, result.Message);
                    return NotFound(result.Message);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetAllConnectionsByUserId failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while retrieving connections");
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetConnection(Guid id)
        {
            _logger.LogInformation("API call: GetConnection with ID: {ConnectionId}", id);

            var result = await _connectService.GetConnectionByIdAsync(id);

            if (!result.Success)
            {
                _logger.LogWarning("GetConnection failed for ID: {ConnectionId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateConnection([FromBody] ConnectDto connectDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: CreateConnection failed due to invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: CreateConnection");

            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;
            
            connectDto.UserId = currentUserId;

            var result = await _connectService.CreateConnectionAsync(connectDto);

            if (!result.Success)
            {
                _logger.LogWarning("CreateConnection failed, Reason: {Reason}", result.Message);
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpPut("{UserId:guid}")]
        public async Task<IActionResult> UpdateConnection(Guid UserId, [FromBody] ConnectDto connectDto)
        {
            if (UserId != connectDto.UserId)
            {
                _logger.LogWarning("API call: UpdateConnection failed due to ID mismatch. Route ID: {UserId}, DTO ID: {DtoId}", UserId, connectDto.UserId);
                return BadRequest("Connection ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: UpdateConnection failed due to invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: UpdateConnection with ID: {UserId}", UserId);

            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

            connectDto.UserId = currentUserId;

            var result = await _connectService.UpdateConnectionAsync(connectDto);

            if (!result.Success)
            {
                _logger.LogWarning("UpdateConnection failed for ID: {ConnectionId}, Reason: {Reason}", UserId, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteConnection(Guid id)
        {
            _logger.LogInformation("API call: DeleteConnection with ID: {ConnectionId}", id);

            var result = await _connectService.DeleteConnectionAsync(id);

            if (!result.Success)
            {
                _logger.LogWarning("DeleteConnection failed for ID: {ConnectionId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }
    }
}
