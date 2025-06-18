using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Request.BusinessPartner;
using UserManagement.Application.Common.Models.User;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BusinessPartnerRequestController : ControllerBase
    {
        private readonly IBusinessPartnerRequestService _businessPartnerRequestService;
        private readonly ILogger<BusinessPartnerRequestController> _logger;

        public BusinessPartnerRequestController(IBusinessPartnerRequestService businessPartnerRequestService, ILogger<BusinessPartnerRequestController> logger)
        {
            _businessPartnerRequestService = businessPartnerRequestService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetBusinessPartnerRequests([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetBusinessPartnerRequests");
            var result = await _businessPartnerRequestService.GetBusinessPartnerRequestsAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBusinessPartnerRequestById(Guid id)
        {
            _logger.LogInformation($"API call: GetBusinessPartnerRequestById with ID {id}");
            var result = await _businessPartnerRequestService.GetBusinessPartnerRequestByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBusinessPartnerRequest([FromBody] BusinessPartnerRequestDto businessPartnerRequestDto)
        {
            _logger.LogInformation("API call: CreateBusinessPartnerRequest");
            var result = await _businessPartnerRequestService.CreateBusinessPartnerRequestAsync(businessPartnerRequestDto);
            return CreatedAtAction(nameof(GetBusinessPartnerRequestById), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBusinessPartnerRequest(Guid id, [FromBody] BusinessPartnerRequestDto businessPartnerRequestDto)
        {
            if (id != businessPartnerRequestDto.Id)
            {
                return BadRequest("ID mismatch");
            }

            _logger.LogInformation($"API call: UpdateBusinessPartnerRequest with ID {id}");
            var result = await _businessPartnerRequestService.UpdateBusinessPartnerRequestAsync(businessPartnerRequestDto);
            return result.Success ? Ok(result) : NotFound(result.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBusinessPartnerRequest(Guid id)
        {
            _logger.LogInformation($"API call: DeleteBusinessPartnerRequest with ID {id}");
            var result = await _businessPartnerRequestService.DeleteBusinessPartnerRequestAsync(id);
            return result.Success ? NoContent() : NotFound(result.Message);
        }
    }

}
