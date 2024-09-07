using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.API.Controllers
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

        [HttpGet]
        public async Task<IActionResult> GetUsers(int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("API call: GetUsers");
            var result = await _userService.GetUsersAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(Guid id)
        {
            _logger.LogInformation($"API call: GetUser with ID {id}");
            var result = await _userService.GetUserByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateUser([FromBody] UserDto userDto)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        _logger.LogWarning("API call: CreateUser with invalid model state");
        //        return BadRequest(ModelState);
        //    }

        //    _logger.LogInformation("API call: CreateUser");
        //    var result = await _userService.CreateUserAsync(userDto);
        //    return CreatedAtAction(nameof(GetUser), new { id = result.Data.Id }, result);
        //}

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UserDto userDto)
        {
            if (id != userDto.Id)
            {
                _logger.LogWarning("API call: UpdateUser with mismatched ID");
                return BadRequest("User ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: UpdateUser with invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation($"API call: UpdateUser with ID {id}");
            var result = await _userService.UpdateUserAsync(userDto);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteUser(Guid id)
        //{
        //    _logger.LogInformation($"API call: DeleteUser with ID {id}");
        //    var result = await _userService.DeleteUserAsync(id);
        //    return result.Success ? Ok(result) : NotFound(result.Message);
        //}
    }
}
