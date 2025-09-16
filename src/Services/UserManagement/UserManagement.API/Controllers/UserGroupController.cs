using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common.Models.UserGroup;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserGroupController : ControllerBase
    {
        private readonly IUserGroupService _userGroupService;
        private readonly ILogger<UserGroupController> _logger;

        public UserGroupController(IUserGroupService userGroupService, ILogger<UserGroupController> logger)
        {
            _userGroupService = userGroupService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserGroups([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetUserGroups");
            var result = await _userGroupService.GetUserGroupsAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserGroupById(Guid id)
        {
            _logger.LogInformation($"API call: GetUserGroupById with ID {id}");
            var result = await _userGroupService.GetUserGroupByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpGet("user/groups")]
        public async Task<IActionResult> GetUserGroupByUserId()
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetUserGroupByUserId failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation($"API call: GetUserGroupByUserId with userID {userId}");
                var result = await _userGroupService.GetUserGroupByUserIdAsync(userId);
                return result.Success ? Ok(result) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetUserGroupByUserId failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while retrieving user groups");
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateUserGroup([FromBody] UserGroupDto userGroupDto)
        {
            _logger.LogInformation("API call: CreateUserGroup");
            var result = await _userGroupService.CreateUserGroupAsync(userGroupDto);
            return CreatedAtAction(nameof(userGroupDto), result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUserGroup([FromBody] UserGroupDto userGroupDto)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: UpdateUserGroup failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                if (userId != userGroupDto.UserId)
                {
                    _logger.LogWarning("API call: UpdateUserGroup failed - UserID mismatch. Token userId: {TokenUserId}, Request userId: {RequestUserId}", userId, userGroupDto.UserId);
                    return BadRequest("UserID mismatch");
                }

                _logger.LogInformation($"API call: UpdateUserGroup with userID {userId}");
                var result = await _userGroupService.UpdateUserGroupAsync(userGroupDto);
                return result.Success ? Ok(result) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: UpdateUserGroup failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while updating user group");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUserGroup([FromBody] UserGroupDto userGroupDto)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: DeleteUserGroup failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                if (userId != userGroupDto.UserId)
                {
                    _logger.LogWarning("API call: DeleteUserGroup failed - UserID mismatch. Token userId: {TokenUserId}, Request userId: {RequestUserId}", userId, userGroupDto.UserId);
                    return BadRequest("UserID mismatch");
                }

                _logger.LogInformation($"API call: DeleteUserGroup with userID {userId}");
                var result = await _userGroupService.DeleteUserGroupAsync(userId, userGroupDto.GroupId);
                return result.Success ? Ok(result) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: DeleteUserGroup failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while deleting user group");
            }
        }
    }

}
