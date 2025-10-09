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
    public class InvitationRequestController : ControllerBase
    {
        private readonly IInvitationRequestService _invitationRequestService;
        private readonly ILogger<InvitationRequestController> _logger;

        public InvitationRequestController(IInvitationRequestService invitationRequestService, ILogger<InvitationRequestController> logger)
        {
            _invitationRequestService = invitationRequestService;
            _logger = logger;
        }

        [HttpGet("user/invitations")]
        public async Task<IActionResult> GetAllInvitationRequestsByUserId()
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetAllInvitationRequestsByUserId failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: GetAllInvitationRequestsByUserId with userId: {UserId}", userId);

                var result = await _invitationRequestService.GetAllInvitationRequestsByUserIdAsync(userId);

                if (!result.Success)
                {
                    _logger.LogWarning("GetAllInvitationRequestsByUserId failed for userId: {UserId}, Reason: {Reason}", userId, result.Message);
                    return NotFound(result.Message);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetAllInvitationRequestsByUserId failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while retrieving invitation requests");
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetInvitationRequestById(Guid id)
        {
            _logger.LogInformation("API call: GetInvitationRequestById with ID: {Id}", id);

            var result = await _invitationRequestService.GetInvitationRequestByIdAsync(id);

            if (result == null)
            {
                _logger.LogWarning("GetInvitationRequestById failed for ID: {Id}, Invitation request not found", id);
                return NotFound("Invitation request not found");
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvitationRequest([FromBody] InvitationRequestDto invitationRequestDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: CreateInvitationRequest failed due to invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: CreateInvitationRequest");

            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

            invitationRequestDto.SenderId = currentUserId;

            var result = await _invitationRequestService.CreateInvitationRequestAsync(invitationRequestDto);

            if (!result.Success)
            {
                _logger.LogWarning("CreateInvitationRequest failed, Reason: {Reason}", result.Message);
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateInvitationRequest([FromBody] InvitationRequestDto invitationRequestDto)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: UpdateInvitationRequest failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                if (userId != invitationRequestDto.ReceiverId)
                {
                    _logger.LogWarning("API call: UpdateInvitationRequest failed due to ID mismatch. Token userId: {TokenUserId}, DTO ReceiverId: {DtoReceiverId}", userId, invitationRequestDto.ReceiverId);
                    return BadRequest("Invitation request ID mismatch");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("API call: UpdateInvitationRequest failed due to invalid model state");
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("API call: UpdateInvitationRequest with ID: {userId}", userId);

                invitationRequestDto.SenderId = userId;

                var result = await _invitationRequestService.UpdateInvitationRequestAsync(userId, invitationRequestDto);

                if (!result.Success)
                {
                    _logger.LogWarning("UpdateInvitationRequest failed for ID: {userId}, Reason: {Reason}", userId, result.Message);
                    return NotFound(result.Message);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: UpdateInvitationRequest failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while updating invitation request");
            }
        }

        [HttpDelete("{senderId:guid}")]
        public async Task<IActionResult> DeleteInvitationRequest(Guid senderId)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: DeleteInvitationRequest failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                if (userId == Guid.Empty)
                {
                    _logger.LogWarning("API call: DeleteInvitationRequest failed due to invalid user ID: {userId}", userId);
                    return BadRequest("Invalid user ID");
                }

                _logger.LogInformation("API call: DeleteInvitationRequest with userId: {userId}, senderId: {senderId}", userId, senderId);

                var result = await _invitationRequestService.DeleteInvitationRequestAsync(userId, senderId);

                if (!result.Success)
                {
                    _logger.LogWarning("DeleteInvitationRequest failed for userId: {userId}, senderId: {senderId}, Reason: {Reason}", userId, senderId, result.Message);
                    return NotFound(result.Message);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: DeleteInvitationRequest failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while deleting invitation request");
            }
        }
    }
}
