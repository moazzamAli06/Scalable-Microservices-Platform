using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserGroupById(string userId)
        {
            _logger.LogInformation($"API call: GetUserGroupById with userID {userId}");
            var result = await _userGroupService.GetUserGroupByUserIdAsync(new Guid(userId));
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
        [HttpPost]
        public async Task<IActionResult> CreateUserGroup([FromBody] UserGroupDto userGroupDto)
        {
            _logger.LogInformation("API call: CreateUserGroup");
            var result = await _userGroupService.CreateUserGroupAsync(userGroupDto);
            return CreatedAtAction(nameof(userGroupDto), result);
        }

        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUserGroup(Guid userId, [FromBody] UserGroupDto userGroupDto)
        {
            if (userId != userGroupDto.UserId)
            {
                return BadRequest("UserID mismatch");
            }

            _logger.LogInformation($"API call: UpdateUserGroup with userID {userId}");
            var result = await _userGroupService.UpdateUserGroupAsync(userGroupDto);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUserGroup(Guid userId, [FromBody] UserGroupDto userGroupDto)
        {
            if (userId != userGroupDto.UserId)
            {
                return BadRequest("UserID mismatch");
            }
            _logger.LogInformation($"API call: DeleteUserGroup with userID {userId}");
            var result = await _userGroupService.DeleteUserGroupAsync(userId, userGroupDto.GroupId);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
    }

}
