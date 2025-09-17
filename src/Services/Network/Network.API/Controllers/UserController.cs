using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Network.Application.Common.Contracts;
using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Enum;
using System.Security.Claims;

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

        [HttpGet("search")]
        public async Task<IActionResult> GetUsers(string? query, int pageNumber = 1, int pageSize = 10, SortbyOrder orderType = SortbyOrder.AlphabeticAsc, SearchType searchType = SearchType.community)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetUsers failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: GetUsers based on query for userId: {UserId}", userId);
                var result = await _userService.SearchUsersAsync(userId, pageNumber, pageSize, query, orderType, searchType);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetUsers failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while searching users");
            }
        }

        [HttpGet("connectedUsers")]
        public async Task<IActionResult> GetConnectedUsers(string? query, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetConnectedUsers failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: Get connected Users based on query for userId: {UserId}", userId);
                var result = await _userService.GetConnectedUsersAsync(userId, pageNumber, pageSize, query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetConnectedUsers failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while retrieving connected users");
            }
        }

        [HttpGet("connection-status/{userId}")]
        public async Task<IActionResult> GetUserConnectionStatus(Guid userId)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var currentUserId))
                {
                    _logger.LogWarning("API call: GetUserConnectionStatus failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: GetUserConnectionStatus for currentUserId: {CurrentUserId}, targetUserId: {TargetUserId}", currentUserId, userId);
                var result = await _userService.UserConnectionStatus(currentUserId, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetUserConnectionStatus failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while checking user connection status");
            }
        }

        [HttpGet("unconnectedUsers")]
        public async Task<IActionResult> GetUncontactedUsersAsync(int pageNumber = 1, int pageSize = 2)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetUncontactedUsersAsync failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: GetUncontactedUsersAsync for userId: {UserId}", userId);
                var result = await _userService.GetUncontactedUsersAsync(userId, pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetUncontactedUsersAsync failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while retrieving uncontacted users");
            }
        }
    }
}
