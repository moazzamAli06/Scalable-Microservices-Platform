using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Promentum.Shared.Common.Exceptions;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Request.CompanyClaimRequest;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.Services;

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
        [HttpPost("{companyId}/claim")]
        [SwaggerOperation(Summary = "Claim a company", Description = "Creates a claim request for a company")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ClaimCompany(Guid companyId)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: ClaimCompany failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: ClaimCompany started for CompanyId: {CompanyId}, UserId: {UserId}", companyId, userId);

                var result = await _claimRequestService.CreateClaimRequestAsync(companyId, userId);

                if (!result.Success)
                {
                    _logger.LogWarning("API call: ClaimCompany failed for CompanyId: {CompanyId}, Reason: {Reason}", companyId, result.Message);
                    return BadRequest(result.Message);
                }

                _logger.LogInformation("API call: ClaimCompany successful for CompanyId: {CompanyId}, UserId: {UserId}", companyId, userId);
                return Ok(result);
            }
            catch (ApiException ex)
            {
                _logger.LogError("API call: ClaimCompany failed for CompanyId: {CompanyId}, Error: {Error}", companyId, ex.Message);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: ClaimCompany failed for CompanyId: {CompanyId}, Error: {Error}", companyId, ex.Message);
                return StatusCode(500, "An error occurred while processing the claim request");
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateClaimRequestAsync([FromBody] CreateClaimRequestDto request)
        {
            _logger.LogInformation("Received request to create claim for CompanyId: {CompanyId}, UserId: {RequestUserId}", request.CompanyId, request.RequestUserId);
            try
            {
                var claimRequest = await _claimRequestService.CreateClaimRequestAsync(request.CompanyId, request.RequestUserId);
                return CreatedAtAction(nameof(GetClaimRequestAsync), new { companyId = request.CompanyId, requestUserId = request.RequestUserId }, claimRequest);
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
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                {
                    return Unauthorized("User context is missing identifier.");
                }

                var updated = await _claimRequestService.UpdateClaimStatusAsync(
                    companyId,
                    requestUserId,
                    status.Status,
                    Guid.Parse(userIdClaim.Value));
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
