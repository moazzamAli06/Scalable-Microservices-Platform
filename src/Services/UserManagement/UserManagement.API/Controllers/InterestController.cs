using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InterestController : ControllerBase
    {
        private readonly IInterestService _interestService;
        private readonly ILogger<InterestController> _logger;

        public InterestController(IInterestService interestService, ILogger<InterestController> logger)
        {
            _interestService = interestService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetInterests([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetInterests");
            var result = await _interestService.GetInterestsAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInterestById(Guid id)
        {
            _logger.LogInformation($"API call: GetInterestById with ID {id}");
            var result = await _interestService.GetInterestByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpPost]
        public async Task<IActionResult> CreateInterest([FromBody] InterestDto interestDto)
        {
            _logger.LogInformation("API call: CreateInterest");
            var result = await _interestService.CreateInterestAsync(interestDto);
            return CreatedAtAction(nameof(GetInterestById), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInterest(Guid id, [FromBody] InterestDto interestDto)
        {
            if (id != interestDto.Id)
            {
                return BadRequest("ID mismatch");
            }

            _logger.LogInformation($"API call: UpdateInterest with ID {id}");
            var result = await _interestService.UpdateInterestAsync(interestDto);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInterest(Guid id)
        {
            _logger.LogInformation($"API call: DeleteInterest with ID {id}");
            var result = await _interestService.DeleteInterestAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
    }

}
