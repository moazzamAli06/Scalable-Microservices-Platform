using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Request.CompanyClaimRequest;
using UserManagement.Domain.Entities;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CompanyClaimRequestController : ControllerBase
    {
        private readonly ICompanyClaimRequestService _claimRequestService;
        private readonly ILogger<CompanyClaimRequestController> _logger;

        public CompanyClaimRequestController(ICompanyClaimRequestService claimRequestService, ILogger<CompanyClaimRequestController> logger)
        {
            _claimRequestService = claimRequestService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateClaimRequestAsync([FromBody] CreateClaimRequestDto request)
        {
            _logger.LogInformation("Received request to create claim for CompanyId: {CompanyId}", request.CompanyId);
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

                var claimRequest = await _claimRequestService.CreateClaimRequestAsync(request.CompanyId, currentUserId);
                return CreatedAtAction(nameof(GetClaimRequestAsync), new { companyId = claimRequest.CompanyId, requestUserId = claimRequest.RequestUserId }, claimRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create claim request for CompanyId: {CompanyId}", request.CompanyId);
                return StatusCode(500, "An error occurred while creating the claim request.");
            }
        }

        [HttpGet("{companyId}")]
        public async Task<IActionResult> GetClaimRequestAsync(Guid companyId)
        {  
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

                _logger.LogInformation("Retrieving claim request for CompanyId: {CompanyId}, UserId: {currentUserId}", companyId, currentUserId);

                var claimRequest = await _claimRequestService.GetClaimRequestAsync(companyId, currentUserId);
                if (claimRequest == null)
                {
                    _logger.LogWarning("Claim request not found for CompanyId: {CompanyId}, UserId: {currentUserId}", companyId, currentUserId);
                    return NotFound();
                }
                return Ok(claimRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve claim request for CompanyId: {CompanyId}", companyId);
                return StatusCode(500, "An error occurred while retrieving the claim request.");
            }
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingClaimRequestsAsync()
        {
            _logger.LogInformation("Retrieving all pending claim requests");
            try
            {
                var pendingRequests = await _claimRequestService.GetPendingClaimRequestsAsync();
                return Ok(pendingRequests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve pending claim requests");
                return StatusCode(500, "An error occurred while retrieving pending claim requests.");
            }
        }

        [HttpGet("pending/{companyId}")]
        public async Task<IActionResult> GetPendingClaimRequestsAgainstCompanyIdAsync(Guid companyId)
        {
            _logger.LogInformation("Retrieving pending claim requests for CompanyId: {CompanyId}", companyId);
            try
            {
                var pendingRequests = await _claimRequestService.GetPendingClaimRequestsAgainstCompanyIdAsync(companyId);
                return Ok(pendingRequests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve pending claim requests for CompanyId: {CompanyId}", companyId);
                return StatusCode(500, "An error occurred while retrieving pending claim requests for the company.");
            }
        }

        [HttpPut("{companyId}/status")]
        public async Task<IActionResult> UpdateClaimStatusAsync(Guid companyId, [FromBody] UpdateClaimStatusDto status)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

                _logger.LogInformation("Updating claim status for CompanyId: {CompanyId}, UserId: {currentUserId} to {Status}", companyId, currentUserId, status.Status);

                var updated = await _claimRequestService.UpdateClaimStatusAsync(companyId, currentUserId, status.Status);
                if (!updated)
                {
                    _logger.LogWarning("Claim request not found for CompanyId: {CompanyId}, UserId: {currentUserId}", companyId, currentUserId);
                    return NotFound();
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update claim status for CompanyId: {CompanyId}", companyId);
                return StatusCode(500, "An error occurred while updating the claim status.");
            }
        }

        [HttpDelete("{companyId}")]
        public async Task<IActionResult> DeleteClaimRequestAsync(Guid companyId)
        {
            
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

                _logger.LogInformation("Deleting claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, currentUserId);
                
                var deleted = await _claimRequestService.DeleteClaimRequestAsync(companyId, currentUserId);
                if (!deleted)
                {
                    _logger.LogWarning("Claim request not found for CompanyId: {CompanyId}, UserId: {currentUserId}", companyId, currentUserId);
                    return NotFound();
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete claim request for CompanyId: {CompanyId}", companyId);
                return StatusCode(500, "An error occurred while deleting the claim request.");
            }
        }
    }
}
