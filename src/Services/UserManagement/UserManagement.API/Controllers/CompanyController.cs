using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Promentum.Shared.Common.Exceptions;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Request.Company;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly ILogger<CompanyController> _logger;
        private readonly ICvrService _cvrService;
        public CompanyController(ICompanyService companyService, ILogger<CompanyController> logger, ICvrService cvrService)
        {
            _companyService = companyService;
            _logger = logger;
            _cvrService = cvrService;
        }
        [AllowAnonymous]
        [HttpGet("verify-cvr/{cvrNumber}")]
        public async Task<IActionResult> VerifyCvrNumber(string cvrNumber)
        {
            _logger.LogInformation("API call: VerifyCvrNumber with CVR: {CvrNumber}", cvrNumber);

            var cvrCompany = await _cvrService.GetCompanyByCvrAsync(cvrNumber);
            if (cvrCompany == null)
            {
                return BadRequest("Invalid or unreachable CVR number");
            }

            //var existingCompany = await _companyService.GetCompanyByCvrNumberAsync(cvrNumber);
            //if (existingCompany != null)
            //{
            //    return Ok(new
            //    {
            //        Message = "CVR verified. Company already exists.",
            //        Company = existingCompany
            //    });
            //}

            return Ok(new
            {
                Message = "CVR verified. Company does not exist and can be created.",
                CvrCompany = cvrCompany
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanies(int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("API call: GetCompanies with pageNumber: {PageNumber}, pageSize: {PageSize}", pageNumber, pageSize);

            var result = await _companyService.GetCompaniesAsync(pageNumber, pageSize);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCompany(Guid id)
        {
            _logger.LogInformation("API call: GetCompany with ID: {CompanyId}", id);

            var result = await _companyService.GetCompanyByIdAsync(id);

            if (!result.Success)
            {
                _logger.LogWarning("GetCompany failed for ID: {CompanyId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpGet("/api/user/{userId:guid}/company")]
        public async Task<IActionResult> GetUserCompanies(Guid userId)
        {
            _logger.LogInformation("API call: GetCompany with userID:", userId);

            var result = await _companyService.GetUserCompaniesAsync(userId);

            if (!result.Success)
            {
                _logger.LogWarning("GetCompany failed for userID: {userId}, Reason: {Reason}", userId, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] CreateCompanyRequest model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: CreateCompany failed due to invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: CreateCompany with Name: {CompanyName}", model.Name);

            if(await _companyService.IsCompanyExist(model.Name))
            {
                return BadRequest("Company already exist");
            }

            var result = await _companyService.CreateCompanyAsync(model);

            if (!result.Success)
            {
                _logger.LogWarning("CreateCompany failed for Name: {CompanyName}, Reason: {Reason}", model.Name, result.Message);
                return BadRequest(result.Message);
            }

            return CreatedAtAction(nameof(GetCompany), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] UpdateCompanyRequest model)
        {
            if (id != model.Id)
            {
                _logger.LogWarning("API call: UpdateCompany failed due to ID mismatch. Route ID: {RouteId}, DTO ID: {DtoId}", id, model.Id);
                return BadRequest("Company ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: UpdateCompany failed due to invalid model state");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: UpdateCompany with ID: {CompanyId}", id);

            var result = await _companyService.UpdateCompanyAsync(model);

            if (!result.Success)
            {
                _logger.LogWarning("UpdateCompany failed for ID: {CompanyId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCompany(Guid id)
        {
            _logger.LogInformation("API call: DeleteCompany with ID: {CompanyId}", id);

            var result = await _companyService.DeleteCompanyAsync(id);

            if (!result.Success)
            {
                _logger.LogWarning("DeleteCompany failed for ID: {CompanyId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }
        [HttpPost("updateProfileImage/{companyId}")]
        public async Task<IActionResult> UpdateProfileImage(Guid companyId, IFormFile? image)
        {
            if (image == null || image.Length == 0)
            {
                return BadRequest("No image uploaded");
            }

            _logger.LogInformation($"Going to upload image for companyId = {companyId}");

            var result = await _companyService.UpdateProfileImage(companyId, image);

            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpDelete("removeProfileImage/{id}")]
        public async Task<IActionResult> RemoveImage(Guid id)
        {
            _logger.LogInformation($"Going to delete image for companyId = {id}");

            try
            {
                var result = await _companyService.RemoveImage(id);
                return result.Success ? Ok(result) : NotFound(result.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while removing the company profile image");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while removing the company profile image");
            }
        }
    }
}
