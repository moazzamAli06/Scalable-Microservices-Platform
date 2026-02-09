using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Network.Application.Common.Contracts;
using Promentum.Shared.utility;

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

        [HttpPost("{userId}/assign-advisor/{advisorId}")]
        public async Task<IActionResult> AssignAdvisor(Guid userId, Guid advisorId)
        {
            try
            {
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
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("{userId}/revoke-advisor")]
        public async Task<IActionResult> RevokeAdvisor(Guid userId)
        {
            try
            {
                var result = await _advisorService.RevokeAdvisorAsync(userId);
                if (result)
                    return Ok(new { Message = "Advisor revoked successfully." });

                return BadRequest(new { Message = "Failed to revoke advisor." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("{userId}/entrepreneurs")]
        public async Task<IActionResult> GetAllAssignedUsersAsync(Guid userId, string? query, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var result = await _advisorService.GetAdvisorAssignedUsersAsync(userId, pageNumber, pageSize, query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("{userId}/uncontacted-entrepreneurs")]
        public async Task<IActionResult> GetUncontactedUsersAsync(Guid userId)
        {
            try
            {
                var result = await _advisorService.GetUncontactedAdvisorUsersAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("{userId}/assigned-users")]
        public async Task<IActionResult> GetAssignedUsersBySubscriptionAsync(Guid userId, string? query, SubscriptionType subscriptionType = SubscriptionType.Premium, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var result = await _advisorService.GetAssignedUsersBasedOnSubscriptionAsync(userId, pageNumber, pageSize, query, subscriptionType);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetAdvisorsAsync()
        {
            try
            {
                var result = await _advisorService.GetAdvisorsAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
