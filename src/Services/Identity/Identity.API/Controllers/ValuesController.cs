using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Identity.API.Controllers
{
	[Route("api/[controller]")]
	
	[ApiController]
	public class ValuesController : ControllerBase
	{
		// GET: api/<ValuesController>
		[HttpGet("Get-Entrepreneur-free")]
        //[Authorize(Policy = "Resource.download_free")]
        public IEnumerable<string> Get()
		{
			return new string[] { "value1", "value2" };
		}

        [HttpGet("Get-Entrepreneur-Advanced")]
        [Authorize(Policy = "Resource.download_premium")]
        public IEnumerable<string> GetPremium()
        {
            return new string[] { "download_premium1", "download_premium2" };
        }

    }
}
