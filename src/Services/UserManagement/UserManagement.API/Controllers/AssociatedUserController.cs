using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.AssociatedUser;

namespace UserManagement.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AssociatedUserController : ControllerBase
    {
        private readonly IAssociatedUserService _associatedUserService;
        private readonly ILogger<AssociatedUserController> _logger;

        public AssociatedUserController(IAssociatedUserService associatedUserService, ILogger<AssociatedUserController> logger)
        {
            _associatedUserService = associatedUserService;
            _logger = logger;
        }

        /// <summary>
        /// Add a user as associated to a company (Admin, Member, Contributor)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddAssociatedUser([FromBody] AssociatedUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: AddAssociatedUser for UserId: {UserId}, CompanyId: {CompanyId}", dto.UserId, dto.CompanyId);

            var result = await _associatedUserService.AddAssociatedUserAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get all associated users of a company
        /// </summary>
        [HttpGet("company/{companyId:guid}")]
        public async Task<IActionResult> GetCompanyUsers(Guid companyId)
        {
            _logger.LogInformation("API call: GetCompanyUsers for CompanyId: {CompanyId}", companyId);

            var result = await _associatedUserService.GetCompanyUsersAsync(companyId);
            return Ok(result);
        }
    }

}
