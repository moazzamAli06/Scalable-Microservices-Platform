using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Subscription.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ValuesController : ControllerBase
	{
		// GET: api/<ValuesController>
		[HttpGet]
		[Authorize(Policy = "view_userPolicy")]
		public IEnumerable<string> Get()
		{
			return new string[] { "value1", "value2" };
		}
		[HttpGet("testAdmin")]
		[Authorize(Policy = "create_userPolicy")]
		public IActionResult testAdmin()
		{
			return Ok("Admin access granted");
		}

	}
}
