using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos;
using UserManagement.Domain.Entities;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CompanyExpertyController : ControllerBase
    {
        private readonly ICompanyExpertyService _companyExpertyService;
        private readonly ILogger<CompanyServiceController> _logger;

        public CompanyExpertyController(ICompanyExpertyService companyExpertyService, ILogger<CompanyServiceController> logger)
        {
            _companyExpertyService = companyExpertyService;
            _logger = logger;
        }

        [HttpGet("company/{companyId}")]
        public async Task<IActionResult> GetAllByCompanyIdAsync(Guid companyId)
        {
            var response = await _companyExpertyService.GetAllByCompanyIdAsync(companyId);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyExpertyByIdAsync(Guid id)
        {
            var response = await _companyExpertyService.GetCompanyExpertyByIdAsync(id);
            return Ok(response);
        }

        [HttpGet("company/{companyId}/experties")]
        public async Task<IActionResult> GetCompanyExpertyByCompanyIdAsync(Guid companyId)
        {
            var response = await _companyExpertyService.GetCompanyExpertyByCompanyIdAsync(companyId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompanyExpertyAsync([FromBody] CompanyExpertyDto companyExpertyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _companyExpertyService.CreateCompanyExpertyAsync(companyExpertyDto);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCompanyExpertyAsync([FromBody] CompanyExpertyDto companyExpertyDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _companyExpertyService.UpdateCompanyExpertyAsync(companyExpertyDto);
            return Ok(response);
        }

        [HttpPut("company/{companyId}/experties")]
        public async Task<IActionResult> UpdateCompanyExpertiesAsync(Guid companyId, [FromBody] List<Guid> expertyIds)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _companyExpertyService.UpdateCompanyExpertiesAsync(companyId, expertyIds);
            return Ok(response);
        }

        [HttpDelete("{userId}/{expertyId}")]
        public async Task<IActionResult> DeleteCompanyExpertyAsync(Guid userId, Guid expertyId)
        {
            var response = await _companyExpertyService.DeleteCompanyExpertyAsync(userId, expertyId);
            return Ok(response);
        }
    }
}
