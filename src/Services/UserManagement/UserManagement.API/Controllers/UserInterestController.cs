using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common.Models.UserInterest;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserInterestController : ControllerBase
    {
        private readonly IUserInterestService _userInterestService;
        private readonly ILogger<UserInterestController> _logger;

        public UserInterestController(IUserInterestService userInterestService, ILogger<UserInterestController> logger)
        {
            _userInterestService = userInterestService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserInterests([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetUserInterests");
            var result = await _userInterestService.GetUserInterestsAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{interestId:guid}")]
        public async Task<IActionResult> GetUserInterestById(Guid interestId)
        {
            _logger.LogInformation($"API call: GetUserInterestById with ID {interestId}");
            var result = await _userInterestService.GetUserInterestByIdAsync(interestId);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpGet("user/interests")]
        public async Task<IActionResult> GetUserInterestByUserId()
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetUserInterestByUserId failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation($"API call: GetUserInterestByUserId with userID {userId}");
                var result = await _userInterestService.GetUserInterestByUserIdAsync(userId);
                return result.Success ? Ok(result) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetUserInterestByUserId failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while retrieving user interests");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserInterest([FromBody] UserInterestDto userInterestDto)
        {
            _logger.LogInformation("API call: CreateUserInterest");
            var result = await _userInterestService.CreateUserInterestAsync(userInterestDto);
            return CreatedAtAction(nameof(GetUserInterestById), new { interestId = result.Data.InterestId }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUserInterest([FromBody] UserInterestDto userInterestDto)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: UpdateUserInterest failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                if (userId != userInterestDto.UserId)
                {
                    _logger.LogWarning("API call: UpdateUserInterest failed - UserID mismatch. Token userId: {TokenUserId}, Request userId: {RequestUserId}", userId, userInterestDto.UserId);
                    return BadRequest("UserID mismatch");
                }

                _logger.LogInformation($"API call: UpdateUserInterest with userID {userId}");
                var result = await _userInterestService.UpdateUserInterestAsync(userInterestDto);
                return result.Success ? Ok(result) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: UpdateUserInterest failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while updating user interest");
            }
        }

        [HttpPut("interests")]
        public async Task<IActionResult> UpdateUserInterests([FromBody] List<Guid> interestIds)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: UpdateUserInterests failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                if (userId == Guid.Empty)
                {
                    return BadRequest("UserID cannot be empty");
                }

                _logger.LogInformation($"API call: UpdateUserInterests with userID {userId}");
                var result = await _userInterestService.UpdateUserInterestsAsync(userId, interestIds);
                return result.Success ? Ok(result) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: UpdateUserInterests failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while updating user interests");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUserInterest([FromBody] UserInterestDto userInterestDto)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: DeleteUserInterest failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                if (userId != userInterestDto.UserId)
                {
                    _logger.LogWarning("API call: DeleteUserInterest failed - UserID mismatch. Token userId: {TokenUserId}, Request userId: {RequestUserId}", userId, userInterestDto.UserId);
                    return BadRequest("UserID mismatch");
                }

                _logger.LogInformation($"API call: DeleteUserInterest with userID {userInterestDto.UserId} and interestId {userInterestDto.InterestId}");
                var result = await _userInterestService.DeleteUserInterestAsync(userId, userInterestDto.InterestId);
                return result.Success ? Ok(result) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: DeleteUserInterest failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while deleting user interest");
            }
        }
    }
}
