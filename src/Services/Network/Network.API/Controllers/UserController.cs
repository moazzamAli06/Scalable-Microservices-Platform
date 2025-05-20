using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Network.Application.Common.Contracts;
using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Enum;

namespace Network.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUsers(Guid userId, string? query, int pageNumber = 1, int pageSize = 10, SortbyOrder orderType = SortbyOrder.AlphabeticAsc, SearchType searchType = SearchType.community)
        {
            _logger.LogInformation("API call: GetUsers based on query");
            var result = await _userService.SearchUsersAsync(userId, pageNumber, pageSize, query, orderType, searchType);
            return Ok(result);
        }

        [HttpGet("{userId}/connectedUsers")]
        public async Task<IActionResult> GetConnectedUsers(Guid userId, string? query, int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("API call: Get connected Users based on query");
            var result = await _userService.GetConnectedUsersAsync(userId, pageNumber, pageSize, query);
            return Ok(result);
        }

        [HttpGet("currentUserId/{currentUserId}/userId/{userId}")]
        public async Task<IActionResult> GetConnectedUsers(Guid currentUserId, Guid userId)
        {
            _logger.LogInformation("API call: Get connected Users based on query");
            var result = await _userService.UserConnectionStatus(currentUserId, userId);
            return Ok(result);
        }

        [HttpGet("{userId}/unconnected-users")]
        public async Task<IActionResult> GetUncontactedUsersAsync(Guid userId, int pageNumber = 1, int pageSize = 2)
        {
            try
            {
                var result = await _userService.GetUncontactedUsersAsync(userId, pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
