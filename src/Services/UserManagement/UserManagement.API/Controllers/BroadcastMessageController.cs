using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Security.Claims;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.BroadcastMessage;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BroadcastMessageController : ControllerBase
    {
        private readonly IBroadcastMessageService _broadcastService;
        private readonly ILogger<BroadcastMessageController> _logger;

        public BroadcastMessageController(IBroadcastMessageService broadcastService, ILogger<BroadcastMessageController> logger)
        {
            _broadcastService = broadcastService;
            _logger = logger;
        }

        /// <summary>
        /// Get all broadcast messages for a company.
        /// </summary>
        [HttpGet("")]
        public async Task<IActionResult> GetBroadCastMessages(Guid? companyId, int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("Fetching broadcast messages for CompanyId: {CompanyId}", companyId);

            var result = await _broadcastService.GetBroadcastMessagesAsync(companyId, pageNumber, pageSize);
            
            return Ok(result);
        }

        /// <summary>
        /// Create a new broadcast message for a company.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BroadcastMessageDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation("Creating broadcast message for CompanyId: {CompanyId}", dto.CompanyId);
            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            dto.CreatedBy = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;
            var result = await _broadcastService.CreateAsync(dto);

            return result.Success
                ? Ok(new { result.Message, Id = result.Data })
                : StatusCode(500, result.Message);
        }

        /// <summary>
        /// Delete a broadcast message by ID.
        /// </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation("Deleting broadcast message with ID: {Id}", id);

            var result = await _broadcastService.DeleteAsync(id);

            return result.Success
                ? Ok(new { result.Message })
                : NotFound(result.Message);
        }
    }

}
