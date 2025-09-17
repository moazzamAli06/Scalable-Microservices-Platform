using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Network.Application.Common.Contracts;
using Promentum.Shared.utility;
using System.Security.Claims;

namespace Network.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AdvisorController : ControllerBase
    {
        private readonly ILogger<AdvisorController> _logger;
        private readonly IAdvisorService _advisorService;
        private readonly IConnectService _connectService;
        public AdvisorController(IAdvisorService advisorService,
            IConnectService connectService,
            ILogger<AdvisorController> logger)
        {
            _advisorService = advisorService;
            _connectService = connectService;
            _logger = logger;
        }

        [HttpPost("assign-advisor/{advisorId}")]
        public async Task<IActionResult> AssignAdvisor(Guid advisorId)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: AssignAdvisor failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: AssignAdvisor for userId: {UserId}, advisorId: {AdvisorId}", userId, advisorId);
                var result = await _advisorService.AssignAdvisorAsync(userId, advisorId);
                if (result)
                {
                    await _connectService.CreateConnectionAsync(new Application.Common.Dtos.ConnectDto { UserId = advisorId, ConnecetedUserId = userId, CreatedAt = DateTime.UtcNow, IsActive = true, IsDeleted = false });
                    return Ok(new { Message = "Advisor assigned successfully." });
                }

                return BadRequest(new { Message = "Failed to assign advisor." });
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: AssignAdvisor failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while assigning advisor");
            }
        }

        [HttpPost("revoke-advisor")]
        public async Task<IActionResult> RevokeAdvisor()
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: RevokeAdvisor failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: RevokeAdvisor for userId: {UserId}", userId);
                var result = await _advisorService.RevokeAdvisorAsync(userId);
                if (result)
                    return Ok(new { Message = "Advisor revoked successfully." });

                return BadRequest(new { Message = "Failed to revoke advisor." });
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: RevokeAdvisor failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while revoking advisor");
            }
        }

        [HttpGet("entrepreneurs")]
        public async Task<IActionResult> GetAllAssignedUsersAsync(string? query, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetAllAssignedUsersAsync failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: GetAllAssignedUsersAsync for userId: {UserId}", userId);
                var result = await _advisorService.GetAdvisorAssignedUsersAsync(userId, pageNumber, pageSize, query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetAllAssignedUsersAsync failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while retrieving assigned users");
            }
        }

        [HttpGet("uncontacted-entrepreneurs")]
        public async Task<IActionResult> GetUncontactedUsersAsync()
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetUncontactedUsersAsync failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: GetUncontactedUsersAsync for userId: {UserId}", userId);
                var result = await _advisorService.GetUncontactedAdvisorUsersAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetUncontactedUsersAsync failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while retrieving uncontacted users");
            }
        }

        [HttpGet("assigned-users")]
        public async Task<IActionResult> GetAssignedUsersBySubscriptionAsync(string? query, SubscriptionType subscriptionType = SubscriptionType.Premium, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetAssignedUsersBySubscriptionAsync failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: GetAssignedUsersBySubscriptionAsync for userId: {UserId}", userId);
                var result = await _advisorService.GetAssignedUsersBasedOnSubscriptionAsync(userId, pageNumber, pageSize, query, subscriptionType);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetAssignedUsersBySubscriptionAsync failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while retrieving assigned users by subscription");
            }
        }

    }
}
