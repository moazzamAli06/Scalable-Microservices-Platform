using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Polly;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Exceptions;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.AssociatedUser;
using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.Request.Company;
using UserManagement.Application.Common.Models.Request.CompanyFavourite;
using UserManagement.Application.Common.Models.Response.Company;
using UserManagement.Infrastructure.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly IAssociatedUserService _associatedUserService;
        private readonly ICompanyClaimRequestService _companyClaimRequestService;
        private readonly ICompanyJoinRequestService _companyJoinRequestService;
        private readonly ICompanyFavouriteService _companyFavouriteService;
        private readonly ILogger<CompanyController> _logger;
        private readonly ICvrService _cvrService;
        public CompanyController(ICompanyService companyService,
            IAssociatedUserService associatedUserService,
            ICompanyClaimRequestService companyClaimRequestService,
            ICompanyFavouriteService companyFavouriteService,
            ICompanyJoinRequestService companyJoinRequestService,
            ILogger<CompanyController> logger, ICvrService cvrService)
        {
            _companyService = companyService;
            _logger = logger;
            _cvrService = cvrService;
            _companyJoinRequestService = companyJoinRequestService;
            _companyFavouriteService = companyFavouriteService;
            _companyClaimRequestService = companyClaimRequestService;
            _associatedUserService = associatedUserService;
        }
       
        [AllowAnonymous]
        [HttpGet("eco")]
        [ProducesResponseType(typeof(PagedResponse<CompanyResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetCompanies(
            [FromQuery] List<Guid>? categoryIds = null,
            [FromQuery] Guid? userId = null,
            [FromQuery] List<Guid>? industryIds = null,
            [FromQuery] int? investmentStage = null,
            [FromQuery] int? investmentSize = null,
            [FromQuery] int? investmentPreference = null,
            [FromQuery] string? searchQuery = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] SortbyOrder sortBy = SortbyOrder.AlphabeticAsc,
            [FromQuery] bool onlyFavourites = false)
        {
            // Validate pagination parameters
            if (pageNumber < 1)
                return BadRequest("Page number must be greater than 0");
            if (pageSize < 1 || pageSize > 100)
                return BadRequest("Page size must be between 1 and 100");

            var request = new CompanyFilterRequest
            {
                UserId = userId,
                CategoryIds = categoryIds ?? new List<Guid>(),
                IndustryIds = industryIds ?? new List<Guid>(),
                InvestmentStage = investmentStage.HasValue
                    ? (InvestmentStage?)investmentStage.Value
                    : null,
                InvestmentSize = investmentSize.HasValue
                    ? (InvestmentSize?)investmentSize.Value
                    : null,
                InvestmentPreference = investmentPreference.HasValue
                    ? (InvestmentPreference?)investmentPreference.Value
                    : null,
                SearchQuery = string.IsNullOrWhiteSpace(searchQuery) ? null : searchQuery.Trim(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                SortBy = sortBy,
                OnlyFavourites = onlyFavourites
            };

            var companies = await _companyService.GetFilteredCompaniesAsync(request);
            return Ok(companies);
        }

        [AllowAnonymous]
        [HttpGet("verify-cvr/{cvrNumber}")]
        public async Task<IActionResult> VerifyCvrNumber(string cvrNumber)
        {
            if (string.IsNullOrWhiteSpace(cvrNumber))
            {
                return BadRequest("CVR number is required");
            }

            _logger.LogInformation("API call: VerifyCvrNumber with CVR: {CvrNumber}", cvrNumber);

            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                _logger.LogWarning("API call: ClaimCompany failed - User ID not found in claims");
                return Unauthorized("User ID not found");
            }
            
            var cvrCompany = await _cvrService.GetCompanyByCvrAsync(cvrNumber);
            if (cvrCompany == null)
            {
                return BadRequest("Invalid or unreachable CVR number");
            }

            var existingCompany = await _companyService.GetCompanyByCvrNumberAsync(cvrNumber, userId);
            if (existingCompany.Data != null)
            {
                return Ok(new ApiResponse<CompanyResponse>(true, "CVR verified. Company already exists.", existingCompany.Data));
            }

            return Ok(new ApiResponse<CompanyResponse>(true, "Company does not exist and can be created.", cvrCompany));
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
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetCompany failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: GetCompany with ID: {CompanyId}, UserId: {UserId}", id, userId);

                var result = await _companyService.GetCompanyByIdAsync(id, userId);

                if (!result.Success)
                {
                    _logger.LogWarning("GetCompany failed for ID: {CompanyId}, Reason: {Reason}", id, result.Message);
                    return NotFound(result.Message);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetCompany failed for ID: {CompanyId}, Error: {Error}", id, ex.Message);
                return StatusCode(500, "An error occurred while retrieving the company");
            }
        }

        // ──────────────────────────────────────────────────────────────
        // 2. NEW: Batch get companies by IDs (THE MOST IMPORTANT ONE)
        // ──────────────────────────────────────────────────────────────
        [HttpGet("batch")]
        public async Task<ActionResult> GetCompaniesBatch(
            [FromQuery] Guid[] ids,
            CancellationToken ct = default)
        {
            if (ids == null || ids.Length == 0 || ids.Length > 500)
                return BadRequest("Provide 1–500 company IDs");

            var distinctIds = ids.Distinct().ToArray();
            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                _logger.LogWarning("API call: GetCompany failed - User ID not found in claims");
                return Unauthorized("User ID not found");
            }

            if (userId == Guid.Empty)
                return Unauthorized("Invalid user authentication");

            _logger.LogInformation("GetCompaniesBatch called with {Count} IDs by UserId: {UserId}", distinctIds.Length, userId);

            var results = await _companyService.GetCompaniesByIdsBatchAsync(distinctIds, userId, ct);

            // Convert to string-keyed dictionary as expected by frontend
            var response = results.ToDictionary(
                kvp => kvp.Key.ToString(),
                kvp => kvp.Value
            );

            return Ok(response);
        }
        //[HttpGet("{id:guid}/userId/{userId:guid}")]
        //public async Task<IActionResult> GetCompany(Guid id, Guid userId)
        //{
        //    _logger.LogInformation("API call: GetCompany with ID: {CompanyId}", id);

        //    var result = await _companyService.GetCompanyByIdAsync(id);
        //    var claim = await _companyClaimRequestService.GetClaimRequestAsync(id, userId);

        //    result.Data.IsCompanyAlreadyClaimedByUser = claim != null ? true : false;
        //    if (!result.Success)
        //    {
        //        _logger.LogWarning("GetCompany failed for ID: {CompanyId}, Reason: {Reason}", id, result.Message);
        //        return NotFound(result.Message);
        //    }

        //    return Ok(result);
        //}

        [HttpGet("/api/user/{userId:guid}/company")]
        public async Task<IActionResult> GetUserCompanies(Guid userId, int pageNumber = 1, int pageSize = 20)
        {
            _logger.LogInformation("API call: GetCompany with userID:", userId);

            var result = await _companyService.GetUserCompaniesAsync(userId, pageNumber, pageSize);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] CreateCompanyRequest model)
        {
            // 1. Validate input model
            if (model == null)
            {
                _logger.LogWarning("API call: CreateCompany failed due to null request model");
                return BadRequest("Request model cannot be null");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API call: CreateCompany failed due to invalid model state for company: {CompanyName}", model.Name);
                return BadRequest(ModelState);
            }

            _logger.LogInformation("API call: CreateCompany started with Name: {CompanyName}, CVR: {CvrNumber}, UserId: {UserId}",
                model.Name, model.CvrNumber, model.UserId);

            try
            {
                // 2. Check user role and set OwnerId
                var userRole = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value;
                bool isSuperAdmin = userRole == UserRoles.SuperAdmin;

                if (!isSuperAdmin && (model.UserId == null || model.UserId == Guid.Empty))
                {
                    _logger.LogWarning("Non-super admin attempted to create company without OwnerId");
                    return BadRequest("OwnerId is required for non-super admin users");
                }

                // Branch based on frontend flag: CVR-based vs manual registration
                if (model.IsCvrBasedRegistration)
                {
                    // CASE 1: CVR-based onboarding (existing behavior)
                    if (string.IsNullOrWhiteSpace(model.CvrNumber))
                    {
                        _logger.LogWarning("CreateCompany: CVR number required when IsCvrBasedRegistration is true.");
                        return BadRequest("CVR number is required.");
                    }

                    // 3. Validate CVR number
                    var cvrCompany = await _cvrService.GetCompanyByCvrAsync(model.CvrNumber);
                    if (cvrCompany == null)
                    {
                        _logger.LogWarning("Invalid or unreachable CVR number: {CvrNumber}", model.CvrNumber);
                        return BadRequest("Invalid or unreachable CVR number");
                    }

                    // 4. Check if company already exists by CVR
                    var existingCompany = await _companyService.GetCompanyByCvrNumberAsync(model.CvrNumber, model.UserId);
                    if (existingCompany?.Success == true)
                    {
                        return await HandleExistingCompanyAsync(model, existingCompany.Data);
                    }
                }
                else
                {
                    // CASE 2: Manual registration without CVR
                    if (string.IsNullOrWhiteSpace(model.Name))
                    {
                        _logger.LogWarning("CreateCompany: Name is required when creating company without CVR.");
                        return BadRequest("Company name is required.");
                    }

                    // Ensure unique company name
                    if (await _companyService.IsCompanyExist(model.Name))
                    {
                        _logger.LogWarning("CreateCompany: Company with name {CompanyName} already exists.", model.Name);
                        return BadRequest("A company with this name already exists.");
                    }

                    // Optional: clear CVR for manual registrations
                    if (string.IsNullOrWhiteSpace(model.CvrNumber))
                    {
                        model.CvrNumber = string.Empty;
                    }
                }

                // 5. Create new company
                var createResult = await _companyService.CreateCompanyAsync(model);
                if (!createResult.Success)
                {
                    _logger.LogWarning("Company creation failed for Name: {CompanyName}, CVR: {CvrNumber}. Reason: {Reason}",
                        model.Name, model.CvrNumber, createResult.Message);
                    return BadRequest(createResult.Message);
                }

                // 6. Associate user as admin
                return await AssociateUserAndReturnResponseAsync(model, createResult.Data, isSuperAdmin);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while creating company with CVR: {CvrNumber}", model.CvrNumber);
                return StatusCode(500, "An unexpected error occurred while creating the company");
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCompany(Guid id, [FromBody] UpdateCompanyRequest model)
        {
            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                _logger.LogWarning("API call: ClaimCompany failed - User ID not found in claims");
                return Unauthorized("User ID not found");
            }
            if (id != model.Id)
            {
                _logger.LogWarning("UpdateCompany failed: ID mismatch. Route ID: {RouteId}, DTO ID: {DtoId}", id, model.Id);
                return BadRequest("Company ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("UpdateCompany failed: Invalid model state.");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("UpdateCompany called for ID: {CompanyId}", id);

            try
            {
                var companyResponse = await _companyService.GetCompanyByIdAsync(id, userId);
                if (companyResponse?.Data is not { } company)
                {
                    _logger.LogWarning("Company not found. ID: {CompanyId}", id);
                    return NotFound("Company not found");
                }
                var claimRequests = company.ClaimRequests;
                var associatedUsers = company.AssociatedUsers;

                bool hasPendingClaim = claimRequests.Any(x => x.RequestUserId == userId && x.Status == Domain.Entities.ClaimRequestStatus.Pending);
                bool isAssociated = associatedUsers.Any(x => x.UserId == userId && !x.IsDeleted);
                bool hasAdmin = associatedUsers.Any(x => x.AssociatedUserType == Domain.Entities.AssociatedUserType.Admin);
                bool isAdmin = associatedUsers.Any(x => x.UserId == userId && ((x.AssociatedUserType == Domain.Entities.AssociatedUserType.Admin) || (x.AssociatedUserType == Domain.Entities.AssociatedUserType.SuperAdmin)));

                // --- Handle Business Scenarios ---
                if (hasPendingClaim)
                    return SuccessResponse("You have already claimed this company.", company);

                if (company.IsCompanyAlreadyExist && isAdmin)
                    return await HandleCompanyUpdateAsync(id, model);

                if (company.IsCompanyAlreadyExist && !isAssociated && hasAdmin)
                    return await HandleCreateCompanyJoinAsync(id, userId);

                if (company.IsCompanyAlreadyExist && !isAssociated && !hasPendingClaim)
                    return await HandleCompanyClaimAsync(id, userId);

                _logger.LogWarning("Invalid company state for update. ID: {CompanyId}", id);
                return BadRequest("Invalid company status");
            }
            catch (ApiException ex)
            {
                _logger.LogError(ex, "UpdateCompany failed for ID: {CompanyId}", id);
                return StatusCode(500, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in UpdateCompany for ID: {CompanyId}", id);
                return StatusCode(500, "An unexpected error occurred");
            }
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
        [HttpPost("favourite")]
        public async Task<IActionResult> CreateCompanyFavourite([FromBody] CompanyFavouriteRequest request)
        {
            if (request == null)
            {
                _logger.LogWarning("CreateCompanyFavourite failed due to null request model");
                return BadRequest("Request model cannot be null");
            }
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("CreateCompanyFavourite failed due to invalid model state");
                return BadRequest(ModelState);
            }
            _logger.LogInformation($"Going to create favourite for companyId = {request.CompanyId} and userId = {request.UserId}");
            if (request.IsFavourite)
            {
                var existingFavourite = await _companyFavouriteService.GetByCompanyIdAndUserIdAsync(request.CompanyId, request.UserId);
                if (existingFavourite.Success)
                {
                    _logger.LogWarning("Company favourite already exists for companyId: {CompanyId} and userId: {UserId}", request.CompanyId, request.UserId);
                    return BadRequest("Company favourite already exists");
                }
                _logger.LogInformation("Creating new company favourite for companyId: {CompanyId} and userId: {UserId}", request.CompanyId, request.UserId);
                await _companyFavouriteService.CreateCompanyFavouriteAsync(new Application.Common.Models.CompanyFavourite.CompanyFavouriteDto { CompanyId = request.CompanyId, UserId = request.UserId});
                return Ok(new ApiResponse<bool>(true,"Company marked as favourite.",true));
            }
                var result = await _companyFavouriteService.DeleteCompanyFavouriteAsync(request.CompanyId, request.UserId);
            return Ok(new ApiResponse<bool>(true, "Company unmarked as favourite.", true));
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

        #region Private Helpers

        private async Task<IActionResult> HandleExistingCompanyAsync(CreateCompanyRequest model, CompanyResponse company)
        {
            var associationResult = await _associatedUserService.AddAssociatedUserAsync(new AssociatedUserDto
            {
                UserId = model.UserId,
                CompanyId = company.Id,
                AssociatedUserType = Domain.Entities.AssociatedUserType.Member,
                CreatedOn = DateTimeOffset.UtcNow,
                CreatedBy = model.UserId
            });

            if (!associationResult.Success)
            {
                _logger.LogWarning("Failed to associate user {UserId} with existing company {CompanyId}: {Reason}",
                    model.UserId, company.Id, associationResult.Message);
                return BadRequest(associationResult.Message);
            }

            return Ok(new
            {
                Message = "Company already exists. User added as a member.",
                Data = company,
                Success = true
            });
        }

        private async Task<IActionResult> AssociateUserAndReturnResponseAsync(CreateCompanyRequest model, CompanyResponse company, bool isSuperAdmin)
        {
            var ownerAssociation = await _associatedUserService.AddAssociatedUserAsync(new AssociatedUserDto
            {
                UserId = model.UserId,
                CompanyId = company.Id,
                AssociatedUserType = isSuperAdmin ? Domain.Entities.AssociatedUserType.SuperAdmin : Domain.Entities.AssociatedUserType.Admin,
                CreatedOn = DateTimeOffset.UtcNow,
                CreatedBy = model.UserId
            });

            if (!ownerAssociation.Success)
            {
                _logger.LogWarning("Failed to associate user {UserId} as admin for company {CompanyId}: {Reason}",
                    model.UserId, company.Id, ownerAssociation.Message);
                return StatusCode(500, new
                {
                    Message = "Company created but failed to associate user as admin",
                    Data = company,
                    Success = false
                });
            }

            return CreatedAtAction(
                nameof(GetCompany),
                new { id = company.Id },
                new
                {
                    Message = "Company created and user added as admin",
                    Data = company,
                    Success = true
                });
        }
        private IActionResult SuccessResponse(string message, object data) =>
            CreatedAtAction(nameof(GetCompany), new { id = ((dynamic)data).Id }, new
            {
                Message = message,
                Data = data,
                Success = true
            });

        private async Task<IActionResult> HandleCompanyUpdateAsync(Guid id, UpdateCompanyRequest model)
        {
            var result = await _companyService.UpdateCompanyAsync(model);
            if (!result.Success)
            {
                _logger.LogWarning("Company update failed. ID: {CompanyId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return SuccessResponse(result.Message, result.Data);
        }

        private async Task<IActionResult> HandleCreateCompanyJoinAsync(Guid companyId, Guid userId)
        {
            var result = await _companyJoinRequestService.CreateJoinRequestAsync(
                companyId, userId);

            if (!result.Success)
            {
                _logger.LogWarning("CreateCompanyJoinRequest failed. ID: {CompanyId}, Reason: {Reason}", companyId, result.Message);
                return BadRequest(result.Message);
            }

            return CreatedAtAction(nameof(GetCompany), new { id = result }, new
            {
                Message = result.Message,
                Data = result,
                Success = true
            });
        }

        private async Task<IActionResult> HandleCompanyClaimAsync(Guid companyId, Guid userId)
        {
            var result = await _companyClaimRequestService.CreateClaimRequestAsync(companyId, userId);
            if (!result.Success)
            {
                _logger.LogWarning("CreateCompanyClaim failed. ID: {CompanyId}, Reason: {Reason}", companyId, result.Message);
                return BadRequest(result.Message);
            }

            return CreatedAtAction(nameof(GetCompany), new { id = result }, new
            {
                Message = result.Message,
                Data = result,
                Success = true
            });
        }

        #endregion
    }
}
