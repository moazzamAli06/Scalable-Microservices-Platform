using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Industory;
using UserManagement.Application.Common.Models.User;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class IndustryController : ControllerBase
    {
        private readonly IIndustryService _IndustryService;
        private readonly ILogger<IndustryController> _logger;

        public IndustryController(IIndustryService IndustryService, ILogger<IndustryController> logger)
        {
            _IndustryService = IndustryService;
            _logger = logger;
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetIndustries([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetIndustries");
            var result = await _IndustryService.GetIndustriesAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetIndustryById(Guid id)
        {
            _logger.LogInformation($"API call: GetIndustryById with ID {id}");
            var result = await _IndustryService.GetIndustryByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpPost]
        public async Task<IActionResult> CreateIndustry([FromBody] IndustryDto IndustryDto)
        {
            _logger.LogInformation("API call: CreateIndustry");
            var result = await _IndustryService.CreateIndustryAsync(IndustryDto);
            return CreatedAtAction(nameof(GetIndustryById), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateIndustry(Guid id, [FromBody] IndustryDto IndustryDto)
        {
            if (id != IndustryDto.Id)
            {
                return BadRequest("ID mismatch");
            }

            _logger.LogInformation($"API call: UpdateIndustry with ID {id}");
            var result = await _IndustryService.UpdateIndustryAsync(IndustryDto);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIndustry(Guid id)
        {
            _logger.LogInformation($"API call: DeleteIndustry with ID {id}");
            var result = await _IndustryService.DeleteIndustryAsync(id);
            return result.Success ? NoContent() : NotFound(result.Message);
        }
    }

}
