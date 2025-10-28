using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
            _logger.LogInformation("Received request to create claim for CompanyId: {CompanyId}, UserId: {RequestUserId}", request.CompanyId, request.RequestUserId);
            try
            {
                var claimRequest = await _claimRequestService.CreateClaimRequestAsync(request.CompanyId, request.RequestUserId);
                return CreatedAtAction(nameof(GetClaimRequestAsync), new { companyId = claimRequest.Request.CompanyId, requestUserId = claimRequest.Request.RequestUserId }, claimRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", request.CompanyId, request.RequestUserId);
                return StatusCode(500, "An error occurred while creating the claim request.");
            }
        }

        [HttpGet("{companyId}/{requestUserId}")]
        public async Task<IActionResult> GetClaimRequestAsync(Guid companyId, Guid requestUserId)
        {
            _logger.LogInformation("Retrieving claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
            try
            {
                var claimRequest = await _claimRequestService.GetClaimRequestAsync(companyId, requestUserId);
                if (claimRequest == null)
                {
                    _logger.LogWarning("Claim request not found for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                    return NotFound();
                }
                return Ok(claimRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                return StatusCode(500, "An error occurred while retrieving the claim request.");
            }
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingClaimRequestsAsync(int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("Retrieving all pending claim requests");
            try
            {
                var pendingRequests = await _claimRequestService.GetClaimRequestsAsync(pageNumber, pageSize);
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

        [HttpPut("{companyId}/{requestUserId}/status")]
        public async Task<IActionResult> UpdateClaimStatusAsync(Guid companyId, Guid requestUserId, [FromBody] UpdateClaimStatusDto status)
        {
            _logger.LogInformation("Updating claim status for CompanyId: {CompanyId}, UserId: {RequestUserId} to {Status}", companyId, requestUserId, status.Status);
            try
            {
                var updated = await _claimRequestService.UpdateClaimStatusAsync(companyId, requestUserId, status.Status);
                if (!updated.Success)
                {
                    _logger.LogWarning("Claim request not found for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                    return NotFound();
                }
                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update claim status for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                return StatusCode(500, "An error occurred while updating the claim status.");
            }
        }

        [HttpDelete("{companyId}/{requestUserId}")]
        public async Task<IActionResult> DeleteClaimRequestAsync(Guid companyId, Guid requestUserId)
        {
            _logger.LogInformation("Deleting claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
            try
            {
                var deleted = await _claimRequestService.DeleteClaimRequestAsync(companyId, requestUserId);
                if (!deleted)
                {
                    _logger.LogWarning("Claim request not found for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                    return NotFound();
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                return StatusCode(500, "An error occurred while deleting the claim request.");
            }
        }
    }
}
