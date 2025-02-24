using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AdvisorController : ControllerBase
    {
        private readonly ILogger<CompanyController> _logger;
        private readonly IAdvisorService _advisorService;
        public AdvisorController(IAdvisorService advisorService, ILogger<CompanyController> logger)
        {
            _advisorService = advisorService;
            _logger = logger;
        }

        [HttpPost("{userId}/assign-advisor/{advisorId}")]
        public async Task<IActionResult> AssignAdvisor(Guid userId, Guid advisorId)
        {
            try
            {
                var result = await _advisorService.AssignAdvisorAsync(userId, advisorId);
                if (result)
                    return Ok(new { Message = "Advisor assigned successfully." });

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
    }
}
