using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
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
        /// Get all associated users of a company
        /// </summary>
        [HttpGet("company/{companyId:guid}")]
        public async Task<IActionResult> GetCompanyUsers(Guid companyId, int pageNumber = 1, int pageSize = 20)
        {
            _logger.LogInformation("API call: GetCompanyUsers for CompanyId: {CompanyId}", companyId);

            var result = await _associatedUserService.GetCompanyUsersAsync(companyId, pageNumber, pageSize);
            return Ok(result);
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
        /// Update an existing user association for a company
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAssociatedUser([FromBody] AssociatedUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: UpdateAssociatedUser for UserId: {UserId}, CompanyId: {CompanyId}", dto.UserId, dto.CompanyId);

            var result = await _associatedUserService.UpdateAssociatedUserAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        /// <summary>
        /// Removes a user-company association.
        /// Only company admins can remove associations.
        /// </summary>
        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveAssociation([FromQuery] Guid userId, [FromQuery] Guid companyId)
        {
            if (companyId == null || userId == null || companyId == Guid.Empty || userId == Guid.Empty)
                return BadRequest("Invalid request data.");

            var currentUserId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value; // Assuming the user ID is stored in the "sub" claim
            if (currentUserId == null)
            {
                _logger.LogWarning("Unauthorized attempt to remove association for User {UserId} in Company {CompanyId}", userId, companyId);
                return Unauthorized("You must be logged in to perform this action.");
            }
            var result = await _associatedUserService.RemoveAssociationAsync(new Guid(currentUserId), userId, companyId);

            if (!result.Success)
            {
                _logger.LogWarning("Failed to remove association for User {UserId} in Company {CompanyId}: {Message}",
                    userId, companyId, result.Message);
                return Forbid(result.Message); // 403 if unauthorized, or 404 if association not found
            }

            return Ok(result); // returns ApiResponse<bool> with message
        }

        /// <summary>
        /// Set a position as default for the current user
        /// </summary>
        [HttpPut("setDefaultPosition/{associatedUserId:guid}")]
        public async Task<IActionResult> SetDefaultPosition(Guid associatedUserId)
        {
            var currentUserId = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId == null)
            {
                _logger.LogWarning("Unauthorized attempt to set default position for AssociatedUser {AssociatedUserId}", associatedUserId);
                return Unauthorized("You must be logged in to perform this action.");
            }

            _logger.LogInformation("API call: SetDefaultPosition for AssociatedUserId: {AssociatedUserId}, UserId: {UserId}", associatedUserId, currentUserId);

            var result = await _associatedUserService.SetDefaultPositionAsync(associatedUserId, new Guid(currentUserId));
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }

}
