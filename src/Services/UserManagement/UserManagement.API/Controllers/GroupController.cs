using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _groupService;
        private readonly ILogger<GroupController> _logger;

        public GroupController(IGroupService groupService, ILogger<GroupController> logger)
        {
            _groupService = groupService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetGroups([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetGroups");
            var result = await _groupService.GetGroupsAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGroupById(Guid id)
        {
            _logger.LogInformation($"API call: GetGroupById with ID {id}");
            var result = await _groupService.GetGroupByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGroup([FromBody] GroupDto groupDto)
        {
            _logger.LogInformation("API call: CreateGroup");
            var result = await _groupService.CreateGroupAsync(groupDto);
            return CreatedAtAction(nameof(GetGroupById), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGroup(Guid id, [FromBody] GroupDto groupDto)
        {
            if (id != groupDto.Id)
            {
                return BadRequest("ID mismatch");
            }

            _logger.LogInformation($"API call: UpdateGroup with ID {id}");
            var result = await _groupService.UpdateGroupAsync(groupDto);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGroup(Guid id)
        {
            _logger.LogInformation($"API call: DeleteGroup with ID {id}");
            var result = await _groupService.DeleteGroupAsync(id);
            return result.Success ? NoContent() : NotFound(result.Message);
        }
    }

}
