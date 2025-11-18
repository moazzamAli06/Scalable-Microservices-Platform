using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Request.CompanyJoinRequest;
using UserManagement.Domain.Entities;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CompanyJoinRequestController : ControllerBase
    {
        private readonly ICompanyJoinRequestService _JoinRequestService;
        private readonly ILogger<CompanyJoinRequestController> _logger;

        public CompanyJoinRequestController(ICompanyJoinRequestService JoinRequestService, ILogger<CompanyJoinRequestController> logger)
        {
            _JoinRequestService = JoinRequestService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateJoinRequestAsync([FromBody] CreateJoinRequestDto request)
        {
            _logger.LogInformation("Received request to create Join for CompanyId: {CompanyId}, UserId: {RequestUserId}", request.CompanyId, request.RequestUserId);
            try
            {
                var JoinRequest = await _JoinRequestService.CreateJoinRequestAsync(request.CompanyId, request.RequestUserId);
                return Ok(JoinRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Join request for CompanyId: {CompanyId}, UserId: {RequestUserId}", request.CompanyId, request.RequestUserId);
                return StatusCode(500, "An error occurred while creating the Join request.");
            }
        }

        [HttpGet("{companyId}/{requestUserId}")]
        public async Task<IActionResult> GetJoinRequestAsync(Guid companyId, Guid requestUserId)
        {
            _logger.LogInformation("Retrieving Join request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
            try
            {
                var JoinRequest = await _JoinRequestService.GetJoinRequestAsync(companyId, requestUserId);
                if (JoinRequest == null)
                {
                    _logger.LogWarning("Join request not found for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                    return NotFound();
                }
                return Ok(JoinRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve Join request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                return StatusCode(500, "An error occurred while retrieving the Join request.");
            }
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingJoinRequestsAsync(int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("Retrieving all pending Join requests");
            try
            {
                var pendingRequests = await _JoinRequestService.GetJoinRequestsAsync(pageNumber, pageSize);
                return Ok(pendingRequests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve pending Join requests");
                return StatusCode(500, "An error occurred while retrieving pending Join requests.");
            }
        }

        [HttpGet("pending/{companyId}")]
        public async Task<IActionResult> GetPendingJoinRequestsAgainstCompanyIdAsync(Guid companyId)
        {
            _logger.LogInformation("Retrieving pending Join requests for CompanyId: {CompanyId}", companyId);
            try
            {
                var pendingRequests = await _JoinRequestService.GetPendingJoinRequestsAgainstCompanyIdAsync(companyId);
                return Ok(pendingRequests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve pending Join requests for CompanyId: {CompanyId}", companyId);
                return StatusCode(500, "An error occurred while retrieving pending Join requests for the company.");
            }
        }

        [HttpPut("{companyId}/{requestUserId}/status")]
        public async Task<IActionResult> UpdateJoinStatusAsync(Guid companyId, Guid requestUserId, [FromBody] UpdateJoinStatusDto status)
        {
            _logger.LogInformation("Updating Join status for CompanyId: {CompanyId}, UserId: {RequestUserId} to {Status}", companyId, requestUserId, status.Status);
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                {
                    return Unauthorized("User context is missing identifier.");
                }

                var updated = await _JoinRequestService.UpdateJoinStatusAsync(
                    companyId,
                    requestUserId,
                    status.Status,
                    Guid.Parse(userIdClaim.Value));
                if (!updated.Success)
                {
                    _logger.LogWarning("Join request not found for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                    return NotFound();
                }
                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update Join status for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                return StatusCode(500, "An error occurred while updating the Join status.");
            }
        }

        [HttpDelete("{companyId}/{requestUserId}")]
        public async Task<IActionResult> DeleteJoinRequestAsync(Guid companyId, Guid requestUserId)
        {
            _logger.LogInformation("Deleting Join request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
            try
            {
                var deleted = await _JoinRequestService.DeleteJoinRequestAsync(companyId, requestUserId);
                if (!deleted)
                {
                    _logger.LogWarning("Join request not found for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                    return NotFound();
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete Join request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                return StatusCode(500, "An error occurred while deleting the Join request.");
            }
        }
    }
}
