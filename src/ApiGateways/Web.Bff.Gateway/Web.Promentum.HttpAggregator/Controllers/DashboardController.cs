using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using System.Net;
using Web.Promentum.HttpAggregator.Services;

namespace Web.Promentum.HttpAggregator.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IRedisUserManager _redisCacheService;

        public DashboardController(IRedisUserManager redisCacheService)
        {
            _redisCacheService = redisCacheService;
        }

        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetDashboardInfo()
        {
            var users = await _redisCacheService.GetAllUsersAsync();

            return Ok(users.OrderBy(u => Guid.NewGuid()).Take(2).ToList());
        }
    }
}
