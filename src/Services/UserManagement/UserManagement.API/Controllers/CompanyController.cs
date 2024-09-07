using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly ILogger<CompanyController> _logger;

        public CompanyController(ICompanyService companyService, ILogger<CompanyController> logger)
        {
            _companyService = companyService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanies(int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("API call: GetCompanies");
            var result = await _companyService.GetCompaniesAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompany(int id)
        {
            _logger.LogInformation($"API call: GetCompany with ID {id}");
            var result = await _companyService.GetCompanyByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] CompanyDto companyDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: CreateCompany with invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: CreateCompany");
            var result = await _companyService.CreateCompanyAsync(companyDto);
            return CreatedAtAction(nameof(GetCompany), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] CompanyDto companyDto)
        {
            if (id != companyDto.Id)
            {
                _logger.LogWarning("API call: UpdateCompany with mismatched ID");
                return BadRequest("Company ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: UpdateCompany with invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation($"API call: UpdateCompany with ID {id}");
            var result = await _companyService.UpdateCompanyAsync(companyDto);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            _logger.LogInformation($"API call: DeleteCompany with ID {id}");
            var result = await _companyService.DeleteCompanyAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }
    }

}
