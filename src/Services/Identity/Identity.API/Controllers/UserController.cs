using Identity.Application.Common.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Identity.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("advisors")]
        public async Task<IActionResult> GetAllAdvisorAsync(int pageNumber, int pageSize)
        {
            var response = await _userService.GetAllAdvisorsAsync(pageNumber, pageSize);
            return Ok(response);
        }
    }
}
