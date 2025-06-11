using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Service;
using UserManagement.Application.Common.Models.User;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceService _serviceService;
        private readonly ILogger<ServiceController> _logger;

        public ServiceController(IServiceService serviceService, ILogger<ServiceController> logger)
        {
            _serviceService = serviceService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetServices([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetServices with pageNumber: {PageNumber}, pageSize: {PageSize}", pageNumber, pageSize);

            var result = await _serviceService.GetServicesAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetServiceById(Guid id)
        {
            _logger.LogInformation("API call: GetServiceById with ID: {ServiceId}", id);

            var result = await _serviceService.GetServiceByIdAsync(id);
            if (!result.Success)
            {
                _logger.LogWarning("Service not found for ID: {ServiceId}", id);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateService([FromBody] ServiceDto serviceDto)
        {
            _logger.LogInformation("API call: CreateService with Name: {ServiceName}", serviceDto.Title);

            var result = await _serviceService.CreateServiceAsync(serviceDto);
            return CreatedAtAction(nameof(GetServiceById), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateService(Guid id, [FromBody] ServiceDto serviceDto)
        {
            if (id != serviceDto.Id)
            {
                _logger.LogWarning("ID mismatch in UpdateService. Route ID: {RouteId}, DTO ID: {DtoId}", id, serviceDto.Id);
                return BadRequest("ID mismatch");
            }

            _logger.LogInformation("API call: UpdateService with ID: {ServiceId}", id);

            var result = await _serviceService.UpdateServiceAsync(serviceDto);
            if (!result.Success)
            {
                _logger.LogWarning("Failed to update service with ID: {ServiceId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteService(Guid id)
        {
            _logger.LogInformation("API call: DeleteService with ID: {ServiceId}", id);

            var result = await _serviceService.DeleteServiceAsync(id);
            if (!result.Success)
            {
                _logger.LogWarning("Failed to delete service with ID: {ServiceId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return NoContent();
        }
    }
}
