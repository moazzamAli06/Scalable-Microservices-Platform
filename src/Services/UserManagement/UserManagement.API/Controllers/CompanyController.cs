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
        private readonly ICompanyFavouriteService _companyFavouriteService;
        private readonly ILogger<CompanyController> _logger;
        private readonly ICvrService _cvrService;
        public CompanyController(ICompanyService companyService,
            IAssociatedUserService associatedUserService,
            ICompanyClaimRequestService companyClaimRequestService,
            ICompanyFavouriteService companyFavouriteService,
            ILogger<CompanyController> logger, ICvrService cvrService)
        {
            _companyService = companyService;
            _logger = logger;
            _cvrService = cvrService;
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

            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

            var request = new CompanyFilterRequest
            {
                UserId = currentUserId,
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
            _logger.LogInformation("API call: VerifyCvrNumber with CVR: {CvrNumber}", cvrNumber);

            var cvrCompany = await _cvrService.GetCompanyByCvrAsync(cvrNumber);
            if (cvrCompany == null)
            {
                return BadRequest("Invalid or unreachable CVR number");
            }

            var existingCompany = await _companyService.GetCompanyByCvrNumberAsync(cvrNumber);
            if (existingCompany != null)
            {
                return Ok(new ApiResponse<CompanyResponse>(true, "CVR verified. Company already exists.", existingCompany.Data));
            }

            return Ok(new ApiResponse<CompanyResponse>(true, "CVR verified. Company does not exist and can be created.", cvrCompany));
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanies(int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("API call: GetCompanies with pageNumber: {PageNumber}, pageSize: {PageSize}", pageNumber, pageSize);

            var result = await _companyService.GetCompaniesAsync(pageNumber, pageSize);

            return Ok(result);
        }
        //[HttpGet("{id:guid}")]
        //public async Task<IActionResult> GetCompany(Guid id)
        //{
        //    _logger.LogInformation("API call: GetCompany with ID: {CompanyId}", id);

        //    var result = await _companyService.GetCompanyByIdAsync(id);

        //    if (!result.Success)
        //    {
        //        _logger.LogWarning("GetCompany failed for ID: {CompanyId}, Reason: {Reason}", id, result.Message);
        //        return NotFound(result.Message);
        //    }

        //    return Ok(result);
        //}

        /// <summary>
        /// Retrieves a company by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the company</param>
        /// <returns>Returns company details including claim status</returns>
        /// <response code="200">Company retrieved successfully</response>
        /// <response code="401">User not authenticated</response>
        /// <response code="404">Company not found</response>
        /// <response code="500">Internal server error</response>
        [HttpGet("{id:guid}")]
        [SwaggerOperation(Summary = "Get company by ID", Description = "Retrieves company details for the authenticated user")]
        [ProducesResponseType(typeof(ApiResponse<CompanyResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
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

                var result = await _companyService.GetCompanyByIdAsync(id);
                var claim = await _companyClaimRequestService.GetClaimRequestAsync(id, userId);

                result.Data.IsCompanyAlreadyClaimedByUser = claim != null ? true : false;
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

        [HttpGet("/api/user/companies")]
        public async Task<IActionResult> GetUserCompanies(int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: GetUserCompanies failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: GetUserCompanies with userID: {UserId}", userId);

                var result = await _companyService.GetUserCompaniesAsync(userId, pageNumber, pageSize);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: GetUserCompanies failed, Error: {Error}", ex.Message);
                return StatusCode(500, "An error occurred while retrieving user companies");
            }
        }

        /// <summary>
        /// Claims a company for the authenticated user
        /// </summary>
        /// <param name="companyId">The unique identifier of the company to claim</param>
        /// <returns>Returns success status and message</returns>
        /// <response code="200">Company claim request submitted successfully</response>
        /// <response code="400">Invalid request or company already claimed</response>
        /// <response code="401">User not authenticated</response>
        /// <response code="404">Company not found</response>
        [HttpPost("{companyId}/claim")]
        [SwaggerOperation(Summary = "Claim a company", Description = "Creates a claim request for a company")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ClaimCompany(Guid companyId)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    _logger.LogWarning("API call: ClaimCompany failed - User ID not found in claims");
                    return Unauthorized("User ID not found");
                }

                _logger.LogInformation("API call: ClaimCompany started for CompanyId: {CompanyId}, UserId: {UserId}", companyId, userId);

                var result = await _companyService.CreateCompanyClaim(companyId, userId);
                
                if (!result.Success)
                {
                    _logger.LogWarning("API call: ClaimCompany failed for CompanyId: {CompanyId}, Reason: {Reason}", companyId, result.Message);
                    return BadRequest(result.Message);
                }

                _logger.LogInformation("API call: ClaimCompany successful for CompanyId: {CompanyId}, UserId: {UserId}", companyId, userId);
                return Ok(result);
            }
            catch (ApiException ex)
            {
                _logger.LogError("API call: ClaimCompany failed for CompanyId: {CompanyId}, Error: {Error}", companyId, ex.Message);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("API call: ClaimCompany failed for CompanyId: {CompanyId}, Error: {Error}", companyId, ex.Message);
                return StatusCode(500, "An error occurred while processing the claim request");
            }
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
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                model.UserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

                // 2. Check user role and set OwnerId
                var userRole = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value;
                bool isSuperAdmin = userRole == UserRoles.SuperAdmin;

                if (!isSuperAdmin && (model.UserId == null || model.UserId == Guid.Empty))
                {
                    _logger.LogWarning("Non-super admin attempted to create company without OwnerId");
                    return BadRequest("OwnerId is required for non-super admin users");
                }

                

                // 3. Validate CVR number
                var cvrCompany = await _cvrService.GetCompanyByCvrAsync(model.CvrNumber);
                if (cvrCompany == null)
                {
                    _logger.LogWarning("Invalid or unreachable CVR number: {CvrNumber}", model.CvrNumber);
                    return BadRequest("Invalid or unreachable CVR number");
                }

                // 4. Check if company already exists
                var existingCompany = await _companyService.GetCompanyByCvrNumberAsync(model.CvrNumber);
                if (existingCompany?.Success == true)
                {
                    return await HandleExistingCompanyAsync(model, existingCompany.Data);
                }

                model.OwnerId = isSuperAdmin ? null : model.UserId;
                // 5. Create new company
                var createResult = await _companyService.CreateCompanyAsync(model);
                if (!createResult.Success)
                {
                    _logger.LogWarning("Company creation failed for CVR: {CvrNumber}. Reason: {Reason}",
                        model.CvrNumber, createResult.Message);
                    return BadRequest(createResult.Message);
                }

                // 6. Associate user as admin
                return await AssociateUserAndReturnResponseAsync(model, createResult.Data);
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

            try
            {
                // Fetch company to check status
                var company = await _companyService.GetCompanyByIdAsync(id);
                if (company == null)
                {
                    _logger.LogWarning("Company with ID {CompanyId} not found", id);
                    return NotFound("Company not found");
                }
                var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
                var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;
                model.UserId = currentUserId;
                // Handle based on company status
                var IsCompanyAlreadyClaimedByUser = company.Data.ClaimRequests.Any(x => x.RequestUserId == currentUserId);

                if (IsCompanyAlreadyClaimedByUser)
                {
                    return CreatedAtAction(
                        nameof(GetCompany),
                        new { id = id },
                        new
                        {
                            Message = "you already claimed.",
                            Data = company,
                            Success = true
                        });
                }
                if (!IsCompanyAlreadyClaimedByUser && company.Data.IsCompanyAlreadyExist && company.Data.OwnerId == currentUserId)
                {
                    // Save scenario: Update company directly
                    var updateResult = await _companyService.UpdateCompanyAsync(model);
                    if (!updateResult.Success)
                    {
                        _logger.LogWarning("UpdateCompany failed for ID: {CompanyId}, Reason: {Reason}", id, updateResult.Message);
                        return NotFound(updateResult.Message);
                    }
                    return CreatedAtAction(
                        nameof(GetCompany),
                        new { id = id },
                        new
                        {
                            Message = updateResult.Message,
                            Data = company,
                            Success = true
                        });
                }
                else if (!IsCompanyAlreadyClaimedByUser && company.Data.IsCompanyAlreadyExist && (company.Data.OwnerId != null && company.Data.OwnerId != currentUserId))
                {
                    // Join scenario: Create company association
                    var associationResult = await _companyService.CreateCompanyAssociation(
                        id,
                        currentUserId, // Assuming UserId is part of UpdateCompanyRequest
                        Domain.Entities.AssociatedUserType.Member // Adjust type as needed
                    );
                    if (!associationResult.Success)
                    {
                        _logger.LogWarning("CreateCompanyAssociation failed for ID: {CompanyId}, Reason: {Reason}", id, associationResult.Message);
                        return BadRequest(associationResult.Message);
                    }
                    return CreatedAtAction(
                        nameof(GetCompany),
                        new { id = id },
                        new
                        {
                            Message = associationResult.Message,
                            Data = company,
                            Success = true
                        });
                }
                else if (!IsCompanyAlreadyClaimedByUser && company.Data.IsCompanyAlreadyExist && company.Data.OwnerId == null)
                {
                    // Claim scenario: Create company claim request
                    var claimResult = await _companyService.CreateCompanyClaim(id, currentUserId);
                    if (!claimResult.Success)
                    {
                        _logger.LogWarning("CreateCompanyClaim failed for ID: {CompanyId}, Reason: {Reason}", id, claimResult.Message);
                        return BadRequest(claimResult.Message);
                    }
                    return CreatedAtAction(
                        nameof(GetCompany),
                        new { id = id },
                        new
                        {
                            Message = claimResult.Message,
                            Data = company,
                            Success = true
                        });
                }
                else
                {
                    _logger.LogWarning("Invalid company status for update. ID: {CompanyId}", id);
                    return BadRequest("Invalid company status");
                }
            }
            catch (ApiException ex)
            {
                _logger.LogError("API call: UpdateCompany failed for ID: {CompanyId}, Error: {Error}", id, ex.Message);
                return StatusCode(500, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("Unexpected error in UpdateCompany for ID: {CompanyId}, Error: {Error}", id, ex.Message);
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
            var userIdClaim = User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            var currentUserId = userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : Guid.Empty;

            _logger.LogInformation($"Going to create favourite for companyId = {request.CompanyId} and userId = {currentUserId}");
            if (request.IsFavourite)
            {
                
                var existingFavourite = await _companyFavouriteService.GetByCompanyIdAndUserIdAsync(request.CompanyId, currentUserId);
                if (existingFavourite.Success)
                {
                    _logger.LogWarning("Company favourite already exists for companyId: {CompanyId} and userId: {UserId}", request.CompanyId, currentUserId);
                    return BadRequest("Company favourite already exists");
                }
                _logger.LogInformation("Creating new company favourite for companyId: {CompanyId} and userId: {UserId}", request.CompanyId, currentUserId);
                await _companyFavouriteService.CreateCompanyFavouriteAsync(new Application.Common.Models.CompanyFavourite.CompanyFavouriteDto { CompanyId = request.CompanyId, UserId = currentUserId });
                return Ok(new ApiResponse<bool>(true,"Company marked as favourite.",true));
            }
                var result = await _companyFavouriteService.DeleteCompanyFavouriteAsync(request.CompanyId, currentUserId);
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

        #region
        private async Task<IActionResult> HandleExistingCompanyAsync(CreateCompanyRequest model, CompanyResponse company)
        {
            var associationResult = await _associatedUserService.AddAssociatedUserAsync(new AssociatedUserDto
            {
                UserId = model.UserId,
                CompanyId = company.Id,
                AssociatedUserType = Domain.Entities.AssociatedUserType.Member,
                CreatedOn = DateTimeOffset.UtcNow,
                CreatedBy = model.OwnerId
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

        private async Task<IActionResult> AssociateUserAndReturnResponseAsync(CreateCompanyRequest model, CompanyResponse company)
        {
            var ownerAssociation = await _associatedUserService.AddAssociatedUserAsync(new AssociatedUserDto
            {
                UserId = model.UserId,
                CompanyId = company.Id,
                AssociatedUserType =  Domain.Entities.AssociatedUserType.Admin,
                CreatedOn = DateTimeOffset.UtcNow,
                CreatedBy = model.OwnerId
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
        #endregion
    }
}
