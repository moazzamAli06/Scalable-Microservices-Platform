using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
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

        [HttpPost]
        public async Task<IActionResult> CreateUserGroup([FromBody] UserGroupDto userGroupDto)
        {
            _logger.LogInformation("API call: CreateUserGroup");
            var result = await _userGroupService.CreateUserGroupAsync(userGroupDto);
            return CreatedAtAction(nameof(GetUserGroupById), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserGroup(Guid id, [FromBody] UserGroupDto userGroupDto)
        {
            if (id != userGroupDto.Id)
            {
                return BadRequest("ID mismatch");
            }

            _logger.LogInformation($"API call: UpdateUserGroup with ID {id}");
            var result = await _userGroupService.UpdateUserGroupAsync(userGroupDto);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserGroup(Guid id)
        {
            _logger.LogInformation($"API call: DeleteUserGroup with ID {id}");
            var result = await _userGroupService.DeleteUserGroupAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
    }

}
