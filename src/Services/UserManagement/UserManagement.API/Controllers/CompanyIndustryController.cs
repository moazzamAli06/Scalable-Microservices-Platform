using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.User;
using UserManagement.Domain.Entities;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CompanyIndustryController : ControllerBase
    {
        private readonly ICompanyIndustryService _CompanyIndustryService;
        private readonly ILogger<CompanyServiceController> _logger;

        public CompanyIndustryController(ICompanyIndustryService CompanyIndustryService, ILogger<CompanyServiceController> logger)
        {
            _CompanyIndustryService = CompanyIndustryService;
            _logger = logger;
        }

        [HttpGet("company/{companyId}")]
        public async Task<IActionResult> GetAllByCompanyIdAsync(Guid companyId)
        {
            var response = await _CompanyIndustryService.GetAllByCompanyIdAsync(companyId);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyIndustriesByIdAsync(Guid id)
        {
            var response = await _CompanyIndustryService.GetCompanyIndustriesByIdAsync(id);
            return Ok(response);
        }

        [HttpGet("company/{companyId}/Industry")]
        public async Task<IActionResult> GetCompanyIndustriesByCompanyIdAsync(Guid companyId)
        {
            var response = await _CompanyIndustryService.GetCompanyIndustriesByCompanyIdAsync(companyId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompanyIndustriesAsync([FromBody] CompanyIndustryDto CompanyIndustryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _CompanyIndustryService.CreateCompanyIndustriesAsync(CompanyIndustryDto);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCompanyIndustriesAsync([FromBody] CompanyIndustryDto CompanyIndustryDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _CompanyIndustryService.UpdateCompanyIndustriesAsync(CompanyIndustryDto);
            return Ok(response);
        }

        [HttpPut("company/{companyId}/Industry")]
        public async Task<IActionResult> UpdateCompanyIndustriesAsync(Guid companyId, [FromBody] List<Guid> IndustryIds)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = await _CompanyIndustryService.UpdateCompanyIndustriesAsync(companyId, IndustryIds);
            return Ok(response);
        }

        [HttpDelete("{userId}/{IndustryId}")]
        public async Task<IActionResult> DeleteCompanyIndustriesAsync(Guid userId, Guid IndustryId)
        {
            var response = await _CompanyIndustryService.DeleteCompanyIndustriesAsync(userId, IndustryId);
            return Ok(response);
        }
    }
}
