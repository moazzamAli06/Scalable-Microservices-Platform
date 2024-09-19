using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExpertyController : ControllerBase
    {
        private readonly IExpertyService _expertyService;
        private readonly ILogger<ExpertyController> _logger;

        public ExpertyController(IExpertyService expertyService, ILogger<ExpertyController> logger)
        {
            _expertyService = expertyService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetExperities([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetExperities");
            var result = await _expertyService.GetExperitiesAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExpertyById(Guid id)
        {
            _logger.LogInformation($"API call: GetExpertyById with ID {id}");
            var result = await _expertyService.GetExpertyByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpPost]
        public async Task<IActionResult> CreateExperty([FromBody] ExpertyDto expertyDto)
        {
            _logger.LogInformation("API call: CreateExperty");
            var result = await _expertyService.CreateExpertyAsync(expertyDto);
            return CreatedAtAction(nameof(GetExpertyById), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExperty(Guid id, [FromBody] ExpertyDto expertyDto)
        {
            if (id != expertyDto.Id)
            {
                return BadRequest("ID mismatch");
            }

            _logger.LogInformation($"API call: UpdateExperty with ID {id}");
            var result = await _expertyService.UpdateExpertyAsync(expertyDto);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExperty(Guid id)
        {
            _logger.LogInformation($"API call: DeleteExperty with ID {id}");
            var result = await _expertyService.DeleteExpertyAsync(id);
            return result.Success ? NoContent() : NotFound(result.Message);
        }
    }

}
