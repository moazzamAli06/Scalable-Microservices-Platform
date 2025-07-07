using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Group;
using UserManagement.Application.Common.Models.User;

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
            _logger.LogInformation("API call: GetGroups with pageNumber: {PageNumber}, pageSize: {PageSize}", pageNumber, pageSize);

            var result = await _groupService.GetGroupsAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetGroupById(Guid id)
        {
            _logger.LogInformation("API call: GetGroupById with ID: {GroupId}", id);

            var result = await _groupService.GetGroupByIdAsync(id);
            if (!result.Success)
            {
                _logger.LogWarning("Group not found for ID: {GroupId}", id);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGroup([FromBody] GroupDto groupDto)
        {
            _logger.LogInformation("API call: CreateGroup with Name: {GroupName}", groupDto.Name);

            var result = await _groupService.CreateGroupAsync(groupDto);
            return CreatedAtAction(nameof(GetGroupById), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateGroup(Guid id, [FromBody] GroupDto groupDto)
        {
            if (id != groupDto.Id)
            {
                _logger.LogWarning("ID mismatch in UpdateGroup. Route ID: {RouteId}, DTO ID: {DtoId}", id, groupDto.Id);
                return BadRequest("ID mismatch");
            }

            _logger.LogInformation("API call: UpdateGroup with ID: {GroupId}", id);

            var result = await _groupService.UpdateGroupAsync(groupDto);
            if (!result.Success)
            {
                _logger.LogWarning("Failed to update group with ID: {GroupId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteGroup(Guid id)
        {
            _logger.LogInformation("API call: DeleteGroup with ID: {GroupId}", id);

            var result = await _groupService.DeleteGroupAsync(id);
            if (!result.Success)
            {
                _logger.LogWarning("Failed to delete group with ID: {GroupId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return NoContent();
        }
    }
}
