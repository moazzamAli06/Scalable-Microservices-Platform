using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.User;
using UserManagement.Infrastructure.Services;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CompanyServiceController : ControllerBase
    {
        private readonly ICompanyServicesService _companyServicesService;
        private readonly ILogger<CompanyServiceController> _logger;

        public CompanyServiceController(ICompanyServicesService companyServicesService, ILogger<CompanyServiceController> logger)
        {
            _companyServicesService = companyServicesService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanyServicess([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetCompanyServicess");
            var result = await _companyServicesService.GetCompanyServicesAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("company/{ServiceId}/services")]
        public async Task<IActionResult> GetCompanyServiceById(Guid ServiceId)
        {
            _logger.LogInformation($"API call: GetCompanyServicesById with serviceID {ServiceId}");
            var result = await _companyServicesService.GetCompanyServiceByIdAsync(ServiceId);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpGet("company/{companyId}")]
        public async Task<IActionResult> GetCompanyServicesById(string companyId)
        {
            _logger.LogInformation($"API call: GetCompanyServicesById with companyId {companyId}");
            var result = await _companyServicesService.GetCompanyServiceByUserIdAsync(new Guid(companyId));
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCompanyServices([FromBody] CompanyServiceDto companyServiceDto)
        {
            _logger.LogInformation("API call: CreateCompanyServices");
            var result = await _companyServicesService.CreateCompanyServiceAsync(companyServiceDto);
            return CreatedAtAction(nameof(companyServiceDto), result);
        }

        [HttpPut("{companyId}")]
        public async Task<IActionResult> UpdateCompanyServices(Guid companyId, [FromBody] CompanyServiceDto companyServiceDto)
        {
            if (companyId != companyServiceDto.CompanyId)
            {
                return BadRequest("UserID mismatch");
            }

            _logger.LogInformation($"API call: UpdateCompanyServices with companyId {companyId}");
            var result = await _companyServicesService.UpdateCompanyServiceAsync(companyServiceDto);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
        [HttpPut("company/{companyId}/userinterests")]
        public async Task<IActionResult> UpdateUserInterest(Guid companyId, [FromBody] List<Guid> interestIds)
        {
            if (companyId == Guid.Empty)
            {
                return BadRequest("CompanyId mismatch");
            }

            _logger.LogInformation($"API call: UpdateCompanyService with companyId {companyId}");
            var result = await _companyServicesService.UpdateCompanyServicesAsync(companyId, interestIds);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
        [HttpDelete("{companyId}")]
        public async Task<IActionResult> DeleteCompanyServices(Guid companyId, [FromBody] CompanyServiceDto companyServiceDto)
        {
            if (companyId != companyServiceDto.CompanyId)
            {
                return BadRequest("UserID mismatch");
            }
            _logger.LogInformation($"API call: DeleteCompanyServices with companyId {companyId}");
            var result = await _companyServicesService.DeleteCompanyServiceAsync(companyId, companyServiceDto.ServiceId);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
    }

}
