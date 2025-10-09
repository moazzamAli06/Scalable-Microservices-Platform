using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Contract;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Request.User;
using UserManagement.Application.Common.Models.User;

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

        [HttpGet("query/")]
        public async Task<IActionResult> GetUsers(string? query, int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("API call: GetUsers based on query");
            var result = await _userService.SearchUsersAsync(pageNumber, pageSize, query);
            return Ok(result);
        }
        [AllowAnonymous]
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
        //public async Task<IActionResult> CreateUser([FromBody] UserRequest model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        _logger.LogWarning("API call: CreateUser with invalid model state");
        //        return BadRequest(ModelState);
        //    }

        //    _logger.LogInformation("API call: CreateUser");
        //    var result = await _userService.CreateUserAsync(model);
        //    return CreatedAtAction(nameof(GetUser), new { id = result.Data.Id }, result);
        //}

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UserRequest model)
        {
            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

            if (id != currentUserId)
            {
                _logger.LogWarning("API call: UpdateUser with mismatched ID");
                return BadRequest(ResponseMessages.ErrorUserIdMissmatch);
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: UpdateUser with invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation($"API call: UpdateUser with ID {id}");
            var result = await _userService.UpdateUserAsync(currentUserId, model);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpPut("profileFieldVisibility/{id}")]
        public async Task<IActionResult> UpdateUserProfile(Guid id, [FromBody] ProfileField model)
        {
            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

            if (id != currentUserId)
            {
                _logger.LogWarning("API call: UpdateUserProfile with mismatched userID");
                return BadRequest(ResponseMessages.ErrorUserIdMissmatch);
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: UpdateUserProfile with invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation($"API call: UpdateUserProfile with ID {id}");
            var result = await _userService.UpdateSensitiveProfileFieldVisbility(currentUserId, model.SensitiveProfileFields, model.Status);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteUser(Guid id)
        //{
        //    _logger.LogInformation($"API call: DeleteUser with ID {id}");
        //    var result = await _userService.DeleteUserAsync(id);
        //    return result.Success ? Ok(result) : NotFound(result.Message);
        //}

        [HttpPost("updateProfileImage")]
        public async Task<IActionResult> UpdateProfileImage(IFormFile? image)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: UpdateProfileImage failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                if (image == null || image.Length == 0)
                {
                    return BadRequest("No image uploaded");
                }

                _logger.LogInformation($"Going to upload image for userId = {userId}");

                var result = await _userService.UpdateProfileImage(userId, image);

                return result.Success ? Ok(result) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: UpdateProfileImage failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while updating profile image");
            }
        }

        [HttpDelete("removeImage")]
        public async Task<IActionResult> RemoveImage()
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: RemoveImage failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation($"Going to delete image for userId = {userId}");

                var result = await _userService.RemoveImage(userId);
                return result.Success ? Ok(result) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while removing the profile image");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while removing the profile image");
            }
        }
    }
}
