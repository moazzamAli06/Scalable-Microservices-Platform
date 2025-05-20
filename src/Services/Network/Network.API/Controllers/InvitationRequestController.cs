using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Network.Application.Common.Contracts;
using Network.Application.Common.Dtos;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Network.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class InvitationRequestController : ControllerBase
    {
        private readonly IInvitationRequestService _invitationRequestService;
        private readonly ILogger<InvitationRequestController> _logger;

        public InvitationRequestController(IInvitationRequestService invitationRequestService, ILogger<InvitationRequestController> logger)
        {
            _invitationRequestService = invitationRequestService;
            _logger = logger;
        }

        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetAllInvitationRequestsByUserId(Guid userId)
        {
            _logger.LogInformation("API call: GetAllInvitationRequestsByUserId with userId: {UserId}", userId);

            var result = await _invitationRequestService.GetAllInvitationRequestsByUserIdAsync(userId);

            if (!result.Success)
            {
                _logger.LogWarning("GetAllInvitationRequestsByUserId failed for userId: {UserId}, Reason: {Reason}", userId, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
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

            var result = await _invitationRequestService.CreateInvitationRequestAsync(invitationRequestDto);

            if (!result.Success)
            {
                _logger.LogWarning("CreateInvitationRequest failed, Reason: {Reason}", result.Message);
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpPut("{userId:guid}")]
        public async Task<IActionResult> UpdateInvitationRequest(Guid userId, [FromBody] InvitationRequestDto invitationRequestDto)
        {
            if (userId != invitationRequestDto.ReceiverId)
            {
                _logger.LogWarning("API call: UpdateInvitationRequest failed due to ID mismatch. Route ID: {userId}, DTO ID: {DtoId}", userId, invitationRequestDto.SenderId);
                return BadRequest("Invitation request ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: UpdateInvitationRequest failed due to invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: UpdateInvitationRequest with ID: {userId}", userId);

            var result = await _invitationRequestService.UpdateInvitationRequestAsync(userId, invitationRequestDto);

            if (!result.Success)
            {
                _logger.LogWarning("UpdateInvitationRequest failed for ID: {userId}, Reason: {Reason}", userId, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpDelete("{userId:guid}")]
        public async Task<IActionResult> DeleteInvitationRequest(Guid userId, Guid senderId)
        {
            if (userId ==  Guid.Empty || userId == null)
            {
                _logger.LogWarning("API call: DeleteInvitationRequest failed due to ID mismatch. Route ID: {userId}", userId);
                return BadRequest("Invitation request ID mismatch");
            }

            var result = await _invitationRequestService.DeleteInvitationRequestAsync(userId, senderId);

            if (!result.Success)
            {
                _logger.LogWarning("DeleteInvitationRequest failed for ID: {Invitation userId}, Reason: {Reason}", userId, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }
    }
}
