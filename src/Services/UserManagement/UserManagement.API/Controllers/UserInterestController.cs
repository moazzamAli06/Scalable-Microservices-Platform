using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos;
using UserManagement.Infrastructure.Services;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserInterestController : ControllerBase
    {
        private readonly IUserInterestService _userInterestService;
        private readonly ILogger<UserInterestController> _logger;

        public UserInterestController(IUserInterestService userInterestServic, ILogger<UserInterestController> logger)
        {
            _userInterestService = userInterestServic;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> GetUserInterests([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetUserInterests");
            var result = await _userInterestService.GetUserInterestsAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{interestId}")]
        public async Task<IActionResult> GetUserInterestById(Guid interestId)
        {
            _logger.LogInformation($"API call: GetUserInterestById with ID {interestId}");
            var result = await _userInterestService.GetUserInterestByIdAsync(interestId);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserInterestById(string userId)
        {
            _logger.LogInformation($"API call: GetUserInterestById with userID {userId}");
            var result = await _userInterestService.GetUserInterestByUserIdAsync(new Guid(userId));
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
        [HttpPost]
        public async Task<IActionResult> CreateUserInterest([FromBody] UserInterestDto userInterestDto)
        {
            _logger.LogInformation("API call: CreateUserInterest");
            var result = await _userInterestService.CreateUserInterestAsync(userInterestDto);
            return CreatedAtAction(nameof(userInterestDto), result);
        }

        // [HttpPut("{userId}")]
        // public async Task<IActionResult> UpdateUserInterest(Guid userId, [FromBody] UserInterestDto userInterestDto)
        // {
        //     if (userId != userInterestDto.UserId)
        //     {
        //         return BadRequest("UserID mismatch");
        //     }

        //     _logger.LogInformation($"API call: UpdateUserInterest with userID {userId}");
        //     var result = await _userInterestService.UpdateUserInterestAsync(userInterestDto);
        //     return result.Success ? Ok(result) : NotFound(result.Message);
        // }

        [HttpPut("{userId}")]
        public async Task<IActionResult> UpdateUserInterest(Guid userId, [FromBody] List<Guid> interestIds)
        {
            if (userId == Guid.Empty)
            {
                return BadRequest("UserID mismatch");
            }

            _logger.LogInformation($"API call: UpdateUserInterest with userID {userId}");
            var result = await _userInterestService.UpdateUserInterestsAsync(userId, interestIds);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
        [HttpDelete("{userId}")]
        public async Task<IActionResult> DeleteUserInterest(Guid userId, [FromBody] UserInterestDto userInterestDto)
        {
            if (userId != userInterestDto.UserId)
            {
                return BadRequest("UserID mismatch");
            }
            _logger.LogInformation($"API call: DeleteUserInterest with userID {userInterestDto.UserId} and interestId {userInterestDto.InterestId}");
            var result = await _userInterestService.DeleteUserInterestAsync(userId, userInterestDto.InterestId);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
    }
}
