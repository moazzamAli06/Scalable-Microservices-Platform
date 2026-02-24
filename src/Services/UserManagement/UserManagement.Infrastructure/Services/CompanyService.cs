using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Common.Exceptions;
using Promentum.Shared.Settings;
using SendGrid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.AssociatedUser;
using UserManagement.Application.Common.Models.Claim;
using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.CompanyCategory;
using UserManagement.Application.Common.Models.CompanyFavourite;
using UserManagement.Application.Common.Models.Join;
using UserManagement.Application.Common.Models.Request.Company;
using UserManagement.Application.Common.Models.Response.Company;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace UserManagement.Infrastructure.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly UserManagementDbContext _context;
        private readonly IStorageManagerService _storageManagerService;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyService> _logger;

        public CompanyService(UserManagementDbContext context,
            IStorageManagerService storageManagerService,
            IMapper mapper, ILogger<CompanyService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _storageManagerService = storageManagerService;
        }

        public async Task<PagedResponse<CompanyResponse>> GetCompaniesAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Getting companies from database");
                var companies = await _context.Companies.Include(x => x.CompanyIndustries).Include(x => x.CompanyCategories)
                                    .Where(x => x.IsActive && !x.IsDeleted).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Companies.Where(x => x.IsActive && !x.IsDeleted).CountAsync();
                var companyDtos = _mapper.Map<IEnumerable<CompanyResponse>>(companies);
                return new PagedResponse<CompanyResponse>(companyDtos, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting companies: {ex.Message}");
                throw new ApiException("Error retrieving companies", 500);
            }
        }

        public async Task<PagedResponse<CompanyFilterResponse>> GetFilteredCompaniesAsync(CompanyFilterRequest request)
        {
            IQueryable<Company> query = _context.Companies
                .AsNoTracking() // Improve performance by disabling change tracking
                .Include(c => c.CompanyCategories).ThenInclude(cc => cc.Category)
                .Include(c => c.CompanyIndustries).ThenInclude(ci => ci.Industry)
                 .Include(c => c.ClaimRequests)
                .Include(c => c.JoinRequests)
                .Include(c => c.CompanyFavourites).ThenInclude(cf => cf.Company)
                .Where(c => c.IsActive && c.IsPublished);

            // Apply favorites filter if OnlyFavourites is true and UserId is provided
            if (request.OnlyFavourites && request.UserId.HasValue)
            {
                query = query.Where(c => c.CompanyFavourites.Any(cf => cf.UserId == request.UserId.Value));
            }

            // Apply search query
            if (!string.IsNullOrWhiteSpace(request.SearchQuery))
            {
                var searchTerm = request.SearchQuery.ToLower();
                query = query.Where(c =>
                    c.Name.ToLower().Contains(searchTerm) ||
                    c.CvrNumber.StartsWith(searchTerm) ||
                    //c.Description.ToLower().Contains(searchTerm) ||
                    //c.Address.ToLower().Contains(searchTerm) ||
                    //c.City.ToLower().Contains(searchTerm) ||
                    c.Country.ToLower().Contains(searchTerm));
            }

            // Apply filters
            if (request.CategoryIds.Any())
            {
                query = query.Where(c => c.CompanyCategories.Any(cc => request.CategoryIds.Contains(cc.CategoryId)));
            }

            if (request.IndustryIds.Any())
            {
                query = query.Where(c => c.CompanyIndustries.Any(ci => request.IndustryIds.Contains(ci.IndustryId)));
            }

            if (request.InvestmentStage.HasValue)
            {
                query = query.Where(c => c.InvestmentStage == (UserManagement.Domain.Entities.InvestmentStage)request.InvestmentStage);
            }

            if (request.InvestmentSize.HasValue)
            {
                query = query.Where(c => c.InvestmentSize == (UserManagement.Domain.Entities.InvestmentSize)request.InvestmentSize.Value);
            }

            if (request.InvestmentPreference.HasValue)
            {
                query = query.Where(c => c.InvestmentPreference == (UserManagement.Domain.Entities.InvestmentPreference)request.InvestmentPreference.Value);
            }

            // Get total count before pagination
            var totalRecords = await query.CountAsync();

            // Apply sorting
            query = request.SortBy switch
            {
                SortbyOrder.AlphabeticAsc => query.OrderBy(c => c.Name),
                SortbyOrder.AlphabeticDesc => query.OrderByDescending(c => c.Name),
                SortbyOrder.RecentlyAdded => query.OrderByDescending(c => c.CreatedOn),

            };

            // Apply pagination
            query = query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize);

            // Project to DTO
            var companies = await query
                .Select(c => new CompanyFilterResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    CvrNumber = c.CvrNumber,
                    IsCvrBasedRegistration = c.IsCvrBasedRegistration,
                    Email = c.Email,
                    ImageUrl = c.ImageUrl,
                    Position = c.Position,
                    Zipcode = c.Zipcode,
                    PhoneNumber = c.PhoneNumber,
                    IsCompanyAlreadyClaimedByUser = c.ClaimRequests.Any(cr => cr.RequestUserId == request.UserId && cr.Status == ClaimRequestStatus.Pending),
                    Description = c.Description,
                    Address = c.Address,
                    IsFavourite = c.CompanyFavourites.Any(cr => cr.UserId == request.UserId),
                    City = c.City,
                    Country = c.Country,
                    WebsiteUrl = c.WebsiteUrl,
                    IsActive = c.IsActive,
                    IsPublished = c.IsPublished,
                    AssociatedUsers = c.AssociatedUsers.Where(x => !x.IsDeleted).Select(u => new AssociatedUserDto { Id = u.Id, UserId = u.UserId, CompanyId = u.CompanyId, AssociatedUserType = u.AssociatedUserType, CreatedBy = u.CreatedBy, CreatedOn = u.CreatedOn, ModifiedBy = u.ModifiedBy, IsDeleted = u.IsDeleted, ModifiedOn = u.ModifiedOn, Position = u.Position, IsDefault = u.IsDefault }).ToList(),
                    IsUserAssociated = c.AssociatedUsers.Any(cr => cr.UserId == request.UserId && !cr.IsDeleted),
                    InvestmentStage = c.InvestmentStage != null ? (UserManagement.Application.Common.Models.Company.InvestmentStage)c.InvestmentStage : null,
                    InvestmentSize = c.InvestmentSize != null ? (UserManagement.Application.Common.Models.Company.InvestmentSize)c.InvestmentSize : null,
                    InvestmentPreference = c.InvestmentPreference != null ? (UserManagement.Application.Common.Models.Company.InvestmentPreference)c.InvestmentPreference : null,
                    CompanyCategories = c.CompanyCategories.Select(cc => new CompanyCategoryDto
                    {
                        CompanyId = cc.CompanyId,
                        CategoryId = cc.CategoryId,
                        Title = cc.Category.Name
                    }).ToList(),
                    CompanyIndustries = c.CompanyIndustries.Select(ci => new CompanyIndustryDto
                    {
                        CompanyId = ci.CompanyId,
                        IndustryId = ci.IndustryId,
                        Title = ci.Industry.Title
                    }).ToList(),
                    CompanyFavourites = c.CompanyFavourites.Count() > 0 ? c.CompanyFavourites.Select(cf => new CompanyFavouriteDto
                    {
                        UserId = cf.UserId,
                        CompanyId = cf.CompanyId
                    }).ToList() : new List<CompanyFavouriteDto>(),
                    ClaimRequests = c.ClaimRequests.Select(cr => new CompanyClaimRequestDto
                    {
                        CompanyId = cr.CompanyId,
                        RequestUserId = cr.RequestUserId,
                        Status = cr.Status,
                        CreatedOn = cr.CreatedOn
                    }).ToList(),
                    JoinRequests = c.JoinRequests.Select(cr => new CompanyJoinRequestDto
                    {
                        CompanyId = cr.CompanyId,
                        RequestUserId = cr.RequestUserId,
                        Status = cr.Status,
                        CreatedOn = cr.CreatedOn
                    }).ToList(),
                    CreatedOn = c.CreatedOn
                })
                .ToListAsync();

            foreach (var company in companies)
            {
                SetCompanyFilterStatusProperties(company, request.UserId ?? Guid.Empty, company.ClaimRequests, company.CompanyFavourites);
            }

            return new PagedResponse<CompanyFilterResponse>(
                companies,
                request.PageNumber,
                request.PageSize,
                totalRecords
            );
        }
        public async Task<ApiResponse<CompanyResponse>> GetCompanyByIdAsync(Guid id, Guid userId)
        {
            try
            {
                _logger.LogInformation($"Getting company with ID {id}");
                var company = await _context.Companies.Include(x => x.CompanyIndustries).ThenInclude(x => x.CompanyServices)
                    .AsNoTracking() // Improve performance by disabling change tracking
                    .Include(x => x.AssociatedUsers.Where(x => 
                    //x.AssociatedUserType != AssociatedUserType.SuperAdmin &&
                    !x.IsDeleted))
                    .Include(c => c.JoinRequests)
                    .Include(x => x.CompanyCategories)
                    .Include(x => x.ClaimRequests)
                .FirstOrDefaultAsync(x => x.Id == id && x.AssociatedUsers.Any(x => x.IsDeleted == false));
                if (company == null)
                {
                    _logger.LogWarning($"Company with ID {id} not found");
                    throw new ApiException(ResponseMessages.ErrorCompanyNotFound, 404);
                }


                var response = _mapper.Map<CompanyResponse>(company);

                foreach (var item in response.AssociatedUsers)
                {
                    var user = await _context.Users.FirstOrDefaultAsync(c => c.Id == item.UserId);
                    if (user != null)
                    {
                        item.Name = user.Name ?? string.Empty;
                        item.Email = user.Email ?? string.Empty;
                    }
                }
                foreach (var item in response.CompanyCategories)
                {
                    item.Title = _context.Categories.FirstOrDefault(c => c.Id == item.CategoryId).Name ?? string.Empty;
                }
                foreach (var item in response.CompanyIndustries)
                {
                    item.Title = _context.Industry.FirstOrDefault(c => c.Id == item.IndustryId).Title ?? string.Empty;
                }

                SetCompanyStatusProperties(response, company, userId);
                return new ApiResponse<CompanyResponse>(true, ResponseMessages.CompanyGetSuccessfully, response);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company with ID {id}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetCompany, 500);
            }
        }

        public async Task<Dictionary<Guid, ApiResponse<CompanyResponse>>> GetCompaniesByIdsBatchAsync(
    Guid[] companyIds,
    Guid requestingUserId,
    CancellationToken ct = default)
        {
            if (companyIds == null || !companyIds.Any())
                return new();

            var distinctIds = companyIds.Distinct().ToArray();

            try
            {
                _logger.LogInformation("Batch fetching {Count} companies", distinctIds.Length);

                // 1. Load companies + includes (single query – safe)
                var companies = await _context.Companies
                    .Include(x => x.CompanyIndustries).ThenInclude(x => x.CompanyServices)
                    .Include(x => x.AssociatedUsers.Where(x =>
                        x.AssociatedUserType != AssociatedUserType.SuperAdmin && !x.IsDeleted))
                    .Include(x => x.CompanyCategories)
                    .Include(x => x.ClaimRequests)
                    .Include(c => c.JoinRequests)
                    .AsNoTracking()
                    .Where(x => distinctIds.Contains(x.Id) &&
                               x.AssociatedUsers.Any(au => !au.IsDeleted))
                    .ToListAsync(ct);

                // 2. Collect foreign keys
                var userIds = companies.SelectMany(c => c.AssociatedUsers).Select(au => au.UserId).Distinct().ToArray();
                var categoryIds = companies.SelectMany(c => c.CompanyCategories).Select(cc => cc.CategoryId).Distinct().ToArray();
                var industryIds = companies.SelectMany(c => c.CompanyIndustries).Select(ci => ci.IndustryId).Distinct().ToArray();

                // 3. Load lookup tables SEQUENTIALLY
                var usersMap = userIds.Any()
                    ? await _context.Users
                        .Where(u => userIds.Contains(u.Id))
                        .Select(u => new { u.Id, u.Name, u.Email })
                        .ToDictionaryAsync(
                            u => u.Id,
                            u => (Name: u.Name ?? "", Email: u.Email ?? ""),
                            ct)
                    : new Dictionary<Guid, (string Name, string Email)>();

                var categoriesMap = categoryIds.Any()
                    ? await _context.Categories
                        .Where(c => categoryIds.Contains(c.Id))
                        .ToDictionaryAsync(c => c.Id, c => c.Name ?? "", ct)
                    : new Dictionary<Guid, string>();

                var industriesMap = industryIds.Any()
                    ? await _context.Industry
                        .Where(i => industryIds.Contains(i.Id))
                        .ToDictionaryAsync(i => i.Id, i => i.Title ?? "", ct)
                    : new Dictionary<Guid, string>();

                // 4. Build result (same as before)
                var result = new Dictionary<Guid, ApiResponse<CompanyResponse>>();

                foreach (var company in companies)
                {
                    var response = _mapper.Map<CompanyResponse>(company);

                    // Enrich users
                    foreach (var item in response.AssociatedUsers)
                    {
                        if (usersMap.TryGetValue(item.UserId, out var user))
                        {
                            item.Name = user.Name ?? string.Empty;
                            item.Email = user.Email ?? string.Empty;
                        }
                    }

                    // Enrich categories & industries
                    foreach (var item in response.CompanyCategories)
                        item.Title = categoriesMap.GetValueOrDefault(item.CategoryId);

                    foreach (var item in response.CompanyIndustries)
                        item.Title = industriesMap.GetValueOrDefault(item.IndustryId);

                    SetCompanyStatusProperties(response, company, requestingUserId);

                    result[company.Id] = new ApiResponse<CompanyResponse>(
                        true,
                        ResponseMessages.CompanyGetSuccessfully,
                        response);
                }

                // Add missing/not found
                foreach (var id in distinctIds.Except(companies.Select(c => c.Id)))
                {
                    result[id] = new ApiResponse<CompanyResponse>(
                        false,
                        ResponseMessages.ErrorCompanyNotFound,
                        null);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCompaniesByIdsBatchAsync");
                return distinctIds.ToDictionary(
                    id => id,
                    id => new ApiResponse<CompanyResponse>(false, "Batch processing error", null));
            }
        }
        public async Task<ApiResponse<CompanyResponse>> GetCompanyByCvrNumberAsync(string cvrNumber, Guid userId)
        {
            try
            {
                _logger.LogInformation("Fetching company by CVR number: {CvrNumber}", cvrNumber);

                var company = await _context.Companies
                    .AsNoTracking() // Improve performance by disabling change tracking
                    .Include(c => c.CompanyIndustries)
                        .ThenInclude(i => i.CompanyServices)
                    .Include(c => c.AssociatedUsers)
                    .Include(c => c.CompanyCategories)
                    .Include(c => c.ClaimRequests) // Include claim requests to avoid extra queries
                    .Include(c => c.JoinRequests)
                    .FirstOrDefaultAsync(c => c.CvrNumber == cvrNumber);

                if (company == null)
                {
                    _logger.LogWarning("Company not found with CVR number: {CvrNumber}", cvrNumber);
                    return new ApiResponse<CompanyResponse>(false, ResponseMessages.ErrorCompanyNotFound, null);
                }

                var response = _mapper.Map<CompanyResponse>(company);
                if (response == null)
                {
                    _logger.LogWarning("Mapping failed for company ID: {CompanyId}", company.Id);
                    return new ApiResponse<CompanyResponse>(false, ResponseMessages.ErrorGetCompany, null);
                }

                // In-memory evaluation to reduce database hits
                SetCompanyStatusProperties(response, company, userId);

                _logger.LogInformation("Company fetched successfully by CVR number: {CvrNumber}", cvrNumber);
                return new ApiResponse<CompanyResponse>(true, ResponseMessages.CompanyGetSuccessfully, response);
            }
            catch (ApiException)
            {
                throw; // Preserve stack trace for handled ApiExceptions
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching company by CVR number: {CvrNumber}", cvrNumber);
                throw new ApiException(ResponseMessages.ErrorGetCompany, 500);
            }
        }
        public async Task<PagedResponse<CompanyResponse>> GetUserCompaniesAsync(Guid userId, int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Retrieving companies for user {UserId}", userId);

                // Validate pagination parameters
                if (pageNumber < 1 || pageSize < 1)
                {
                    _logger.LogWarning("Invalid pagination parameters: pageNumber={PageNumber}, pageSize={PageSize}", pageNumber, pageSize);
                    throw new ApiException("Invalid pagination parameters", 400);
                }

                // Define the query
                // Ensure that the company where the current user has the default position
                // is always ordered first, followed by the remaining companies by CreatedOn
                var query = _context.Companies
                    .AsNoTracking() // Improve performance by disabling change tracking
                    .Include(x => x.CompanyIndustries)
                    .ThenInclude(x => x.CompanyServices)
                    .Include(x => x.ClaimRequests)
                    .Include(x => x.JoinRequests)
                    .Include(x => x.AssociatedUsers)
                    .Include(x => x.CompanyCategories)
                    .Where(x => x.AssociatedUsers.Any(u => u.UserId == userId && !u.IsDeleted)
                        || x.ClaimRequests.Any(cl => cl.RequestUserId == userId && cl.Status == ClaimRequestStatus.Pending)
                        || x.JoinRequests.Any(cl => cl.RequestUserId == userId && cl.Status == JoinRequestStatus.Pending))
                    // Order so that the company with user's default position comes first
                    .OrderByDescending(x => x.AssociatedUsers.Any(u => u.UserId == userId && u.IsDefault && !u.IsDeleted))
                    .ThenByDescending(x => x.CreatedOn);

                // Execute queries sequentially
                var totalRecordsCount = await query.CountAsync();
                var companiesList = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

                if (!companiesList.Any())
                {
                    _logger.LogInformation("No companies found for user {UserId}", userId);
                    return new PagedResponse<CompanyResponse>([], pageNumber, pageSize, 0);
                }


                var companyResponses = _mapper.Map<List<CompanyResponse>>(companiesList);
                foreach (var company in companyResponses)
                {
                    SetCompanyStatusProperties(company, companiesList.First(c => c.Id == company.Id), userId);

                    company.CompanyCategories = company.CompanyCategories.Select(cc => new CompanyCategoryDto
                    {
                        CompanyId = cc.CompanyId,
                        CategoryId = cc.CategoryId,
                        Title = _context.Categories.FirstOrDefault(c => c.Id == cc.CategoryId).Name ?? string.Empty
                    }).ToList();

                    company.CompanyIndustries = company.CompanyIndustries.Select(ci => new CompanyIndustryDto
                    {
                        CompanyId = ci.CompanyId,
                        IndustryId = ci.IndustryId,
                        Title = _context.Industry.FirstOrDefault(i => i.Id == ci.IndustryId).Title ?? string.Empty
                    }).ToList();
                }

                return new PagedResponse<CompanyResponse>(companyResponses, pageNumber, pageSize, totalRecordsCount);
            }
            catch (ApiException)
            {
                throw; // Propagate ApiException as is
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve companies for user {UserId}", userId);
                throw new ApiException(ResponseMessages.ErrorGetCompany, 500);
            }
        }
        public async Task<ApiResponse<CompanyResponse>> GetCompanyByNameAsync(string companyName)
        {
            try
            {
                _logger.LogInformation($"Getting company with companyName {companyName}");
                var company = await _context.Companies.SingleOrDefaultAsync(x => x.Name == companyName);
                if (company == null)
                {
                    _logger.LogWarning(companyName);
                    throw new ApiException("Company not found", 404);
                }

                var response = _mapper.Map<CompanyResponse>(company);
                return new ApiResponse<CompanyResponse>(true, ResponseMessages.CompanyGetSuccessfully, response);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company with companyName {companyName}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetCompany, 500);
            }
        }
        public async Task<bool> IsCompanyExist(string companyName)
        {
            try
            {
                _logger.LogInformation($"Getting company with name {companyName}");
                var result = await _context.Companies.AnyAsync(x => x.Name == companyName);
                return result;
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company with name {companyName}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetCompany, 500);
            }
        }
        public async Task<ApiResponse<CompanyResponse>> CreateCompanyAsync(CreateCompanyRequest model)
        {
            ArgumentNullException.ThrowIfNull(model, nameof(model));

            _logger.LogInformation("Creating new company with name: {CompanyName}", model.Name);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Create company
                var company = new Company
                {
                    CvrNumber = model.CvrNumber,
                    IsCvrBasedRegistration = model.IsCvrBasedRegistration,
                    Name = model.Name,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    ImageUrl = model.ImageUrl,
                    Position = model.Position,
                    Description = model.Description,
                    Address = model.Address,
                    Zipcode = model.Zipcode,
                    City = model.City,
                    Country = model.Country,
                    WebsiteUrl = model.WebsiteUrl,
                    CreatedBy = model.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsPublished = true,
                    IsActive = true,
                    CompanyType = (UserManagement.Domain.Entities.CompanyType)model.CompanyType
                };
                await _context.Companies.AddAsync(company);
                await _context.SaveChangesAsync();

                // Handle image upload
                if (model.Image?.Length > 0)
                {
                    var imageResponse = await this.UpdateProfileImage(company.Id, model.Image);
                    company.ImageUrl = imageResponse.Data;
                    await _context.SaveChangesAsync();
                }

                // Process industries and services
                if (model.CompanyIndustries?.Any() == true)
                {
                    var (industries, services) = await CreateCompanyIndustriesAndServicesAsync(company.Id, model.CompanyIndustries);

                    if (industries.Any())
                    {
                        await _context.CompanyIndustries.AddRangeAsync(industries);
                    }

                    // if (services.Any())
                    // {
                    //     await _context.CompanyServices.AddRangeAsync(services);
                    // }

                    if (industries.Any() || services.Any())
                    {
                        await _context.SaveChangesAsync();
                    }
                }

                // Process categories
                if (model.CompanyCategories?.Any() == true)
                {
                    var categories = await CreateCompanyCategoriesAsync(company.Id, model.CompanyCategories);

                    if (categories.Any())
                    {
                        await _context.CompanyCategories.AddRangeAsync(categories);
                        await _context.SaveChangesAsync();
                    }
                }

                await transaction.CommitAsync();

                var responseDto = _mapper.Map<CompanyResponse>(company);
                return new ApiResponse<CompanyResponse>(true, ResponseMessages.CompanyCreatedSuccessfully, responseDto);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Failed to create company");
                throw new ApiException("Failed to create company", 500, ex);
            }
        }

        public async Task<ApiResponse<CompanyResponse>> UpdateCompanyAsync(UpdateCompanyRequest model)
        {
            ArgumentNullException.ThrowIfNull(model, nameof(model));

            _logger.LogInformation("Updating company with ID: {CompanyId}", model.Id);

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Fetch company
                var company = await _context.Companies.FindAsync(model.Id);
                if (company == null)
                {
                    _logger.LogWarning("Company with ID {CompanyId} not found", model.Id);
                    throw new ApiException(ResponseMessages.ErrorCompanyNotFound, 404);
                }

                company.Name = model.Name;
                company.CvrNumber = model.CvrNumber ?? company.CvrNumber;
                company.Email = model.Email;
                company.PhoneNumber = model.PhoneNumber;
                company.Address = model.Address;
                company.City = model.City;
                company.Country = model.Country;
                company.ImageUrl = model.ImageUrl;
                company.Position = model.Position;
                company.Description = model.Description;
                company.Zipcode = model.Zipcode;
                company.WebsiteUrl = model.WebsiteUrl;
                // Persist registration mode flag (CVR-based vs manual)
                company.IsCvrBasedRegistration = model.IsCvrBasedRegistration;
                company.CompanyType = model.CompanyType == Application.Common.Models.Company.CompanyType.Business ? Domain.Entities.CompanyType.Business : Domain.Entities.CompanyType.Holding;
                company.ModifiedBy = model.UserId;
                company.ModifiedOn = DateTime.UtcNow;
                company.IsPublished = true;
                company.IsActive = true;
                company.InvestmentPreference = model.InvestmentPreference != null ? (UserManagement.Domain.Entities.InvestmentPreference)model.InvestmentPreference : null;
                company.InvestmentSize = model.InvestmentSize != null ? (UserManagement.Domain.Entities.InvestmentSize)model.InvestmentSize : null;
                company.InvestmentStage = model.InvestmentStage != null ? (UserManagement.Domain.Entities.InvestmentStage)model.InvestmentStage : null;


                // Clear existing industries and services
                await ClearExistingIndustriesAndServicesAsync(model.Id);

                // Clear existing categories
                await ClearExistingCategoriesAsync(model.Id);

                // Add new industries and services
                if (model.CompanyIndustries?.Any() == true)
                {
                    var (industries, services) = CreateIndustriesAndServices(model.Id, model.CompanyIndustries);

                    if (industries.Any())
                    {
                        await _context.CompanyIndustries.AddRangeAsync(industries);
                    }

                    if (services.Any())
                    {
                        await _context.CompanyServices.AddRangeAsync(services);
                    }
                }

                // Add new categories
                if (model.CompanyCategories?.Any() == true)
                {
                    var categories = await CreateCompanyCategoriesAsync(company.Id, model.CompanyCategories);

                    if (categories.Any())
                    {
                        await _context.CompanyCategories.AddRangeAsync(categories);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var result = _mapper.Map<CompanyResponse>(company);

                return new ApiResponse<CompanyResponse>(true, ResponseMessages.CompanyUpdatedSuccessfully, result);
            }
            catch (ApiException)
            {
                await transaction.RollbackAsync();
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Failed to update company with ID: {CompanyId}", model.Id);
                throw new ApiException(ResponseMessages.ErrorUpdatingCompany, 500, ex);
            }
        }

        public async Task<ApiResponse<bool>> DeleteCompanyAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting company with ID {id}");
                var company = await _context.Companies.FindAsync(id);
                if (company == null)
                {
                    _logger.LogWarning($"Company with ID {id} not found");
                    throw new ApiException("Company not found", 404);
                }

                // Clear existing industries and services
                await ClearExistingIndustriesAndServicesAsync(id);

                // Clear existing categories
                await ClearExistingCategoriesAsync(id);

                _context.Companies.Remove(company);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Company deleted successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting company with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting company", 500);
            }
        }
        public async Task<ApiResponse<string>> UpdateProfileImage(Guid companyId, IFormFile? image)
        {
            _logger.LogInformation($"Going to upload image for companyId = {companyId}");

            try
            {
                // Check if the company exists
                var entity = await _context.Companies.FirstOrDefaultAsync(x => x.Id == companyId);
                if (entity == null)
                {
                    _logger.LogWarning($"Company with ID {companyId} not found");
                    return new ApiResponse<string>(false, "Company not found", null);
                }

                // Check if the image is provided
                if (image == null)
                    return new ApiResponse<string>(false, "Image file not provided", null);

                string fullPath = FilePathSettings.GetCompanyProfileImagePath(companyId.ToString(), image.FileName);

                // Upload image and get URL
                string url = string.IsNullOrEmpty(entity.ImageUrl) ? await _storageManagerService.UploadImageAndGetUrl(image, fullPath) : await _storageManagerService.UpdateImageAndGetUrl(entity.ImageUrl, image, fullPath);

                if (string.IsNullOrEmpty(url))
                {
                    _logger.LogError("Failed to upload image, received empty URL");
                    return new ApiResponse<string>(false, "Failed to upload image", null);
                }

                // Update user's image URL and save changes
                entity.ImageUrl = url;
                await _context.SaveChangesAsync();

                return new ApiResponse<string>(true, "Profile image updated successfully", url);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the profile image");
                throw new ApiException("An error occurred while updating the profile image", 500);
            }
        }

        public async Task<ApiResponse<bool>> RemoveImage(Guid companayId)
        {
            _logger.LogInformation($"Going to delelte image for company");
            var entity = await _context.Companies.FirstAsync(x => x.Id == companayId);

            if (entity != null)
            {
                entity.ImageUrl = await _storageManagerService.DeleteImage(entity.ImageUrl) == true ? string.Empty : entity.ImageUrl;

                return await _context.SaveChangesAsync() > 0 ? new ApiResponse<bool>(true, "Company profile image deleted.", true) : new ApiResponse<bool>(false, "Failed to delete image", false);
            }
            return new ApiResponse<bool>(false, "Failed to delete image", false);
        }

        #region private
        private async Task<(List<CompanyIndustry> Industries, List<Domain.Entities.CompanyService> Services)>
            CreateCompanyIndustriesAndServicesAsync(Guid companyId, ICollection<Application.Common.Models.Company.CompanyIndustryRequest> industryRequests)
        {
            var industries = new List<CompanyIndustry>();
            var services = new List<Domain.Entities.CompanyService>();

            // Fetch existing industries and services in bulk
            var existingIndustries = await _context.CompanyIndustries
                .Where(ci => ci.CompanyId == companyId)
                .Select(ci => ci.IndustryId)
                .ToListAsync();

            // var existingServices = await _context.CompanyServices
            //     .Where(cs => cs.CompanyId == companyId)
            //     .Select(cs => new { cs.IndustryId, cs.ServiceId })
            //     .ToListAsync();

            foreach (var request in industryRequests)
            {
                // Add new industry if not exists
                if (!existingIndustries.Contains(request.IndustryId))
                {
                    industries.Add(new CompanyIndustry
                    {
                        CompanyId = companyId,
                        IndustryId = request.IndustryId
                    });

                    // Process services for this industry
                    // if (request.CompanyServices?.Any() == true)
                    // {
                    //     foreach (var service in request.CompanyServices)
                    //     {
                    //         // Add new service if not exists
                    //         if (!existingServices.Any(es => es.IndustryId == request.IndustryId && es.ServiceId == service.ServiceId))
                    //         {
                    //             services.Add(new Domain.Entities.CompanyService
                    //             {
                    //                 CompanyId = companyId,
                    //                 IndustryId = request.IndustryId,
                    //                 ServiceId = service.ServiceId
                    //             });
                    //         }
                    //     }
                    // }
                }
            }

            return (industries, services);
        }
        private async Task<List<CompanyCategory>> CreateCompanyCategoriesAsync(Guid companyId, ICollection<Application.Common.Models.CompanyCategory.CompanyCategoryRequest> companyCategoryRequests)
        {
            var categories = new List<CompanyCategory>();

            // Fetch existing categories in bulk
            var existingCategories = await _context.CompanyCategories
                .Where(ci => ci.CompanyId == companyId)
                .Select(ci => ci.CategoryId)
                .ToListAsync();

            foreach (var request in companyCategoryRequests)
            {
                // Add new industry if not exists
                if (!existingCategories.Contains(request.CategoryId))
                {
                    categories.Add(new CompanyCategory
                    {
                        CompanyId = companyId,
                        CategoryId = request.CategoryId
                    });

                }
            }

            return categories;
        }
        private void UpdateCompanyProperties(Company company, UpdateCompanyRequest model)
        {
            company.Name = model.Name;
            company.Email = model.Email;
            company.PhoneNumber = model.PhoneNumber;
            company.Address = model.Address;
            company.City = model.City;
            company.Country = model.Country;
            company.ImageUrl = model.ImageUrl;
            company.Position = model.Position;
            company.Description = model.Description;
            company.Zipcode = model.Zipcode;
            company.WebsiteUrl = model.WebsiteUrl;
            company.InvestmentPreference = (UserManagement.Domain.Entities.InvestmentPreference)model.InvestmentPreference;
            company.InvestmentSize = (UserManagement.Domain.Entities.InvestmentSize)model.InvestmentSize;
            company.InvestmentStage = (UserManagement.Domain.Entities.InvestmentStage)model.InvestmentStage;
            company.CompanyType = model.CompanyType == Application.Common.Models.Company.CompanyType.Business
                ? Domain.Entities.CompanyType.Business
                : Domain.Entities.CompanyType.Holding;
            company.ModifiedBy = model.UserId;
            company.ModifiedOn = DateTime.UtcNow;
            company.IsPublished = model.IsPublished;
            company.IsActive = model.IsActive;
        }

        private async Task ClearExistingIndustriesAndServicesAsync(Guid companyId)
        {
            var industries = _context.CompanyIndustries.Where(x => x.CompanyId == companyId);
            var services = _context.CompanyServices.Where(x => x.CompanyId == companyId);

            _context.CompanyIndustries.RemoveRange(industries);
            _context.CompanyServices.RemoveRange(services);
            await _context.SaveChangesAsync();
        }

        private async Task ClearExistingCategoriesAsync(Guid companyId)
        {
            var categories = _context.CompanyCategories.Where(x => x.CompanyId == companyId);
            var services = _context.CompanyCategories.Where(x => x.CompanyId == companyId);

            _context.CompanyCategories.RemoveRange(categories);
            await _context.SaveChangesAsync();
        }

        private (List<CompanyIndustry> Industries, List<Domain.Entities.CompanyService> Services)
            CreateIndustriesAndServices(Guid companyId, IEnumerable<Application.Common.Models.Company.CompanyIndustryRequest> industryRequests)
        {
            var industries = new List<CompanyIndustry>();
            var services = new List<Domain.Entities.CompanyService>();

            foreach (var request in industryRequests)
            {
                industries.Add(new CompanyIndustry
                {
                    CompanyId = companyId,
                    IndustryId = request.IndustryId
                });

                // if (request.CompanyServices?.Any() == true)
                // {
                //     services.AddRange(request.CompanyServices.Select(service => new Domain.Entities.CompanyService
                //     {
                //         CompanyId = companyId,
                //         IndustryId = request.IndustryId,
                //         ServiceId = service.ServiceId
                //     }));
                // }
            }

            return (industries, services);
        }
        private void SetCompanyStatusProperties(CompanyResponse response, Company company, Guid userId)
        {
            response.IsCompanyAlreadyExist = true;
            response.IsCompanyOpenToClaim = !company.AssociatedUsers.Any(x => x.CompanyId == company.Id && x.AssociatedUserType == AssociatedUserType.Admin && !x.IsDeleted)
                && !(company.AssociatedUsers.Count(x => x.CompanyId == company.Id && x.AssociatedUserType != AssociatedUserType.SuperAdmin && !x.IsDeleted) > 0);
            response.IsCompanyAlreadyClaimedByUser = company.ClaimRequests.Any(x => x.RequestUserId == userId && x.Status == ClaimRequestStatus.Pending);
            response.IsPendingJoinRequestByUser = company.JoinRequests.Any(x => x.RequestUserId == userId && x.Status == JoinRequestStatus.Pending);
            response.IsAssociated = company.AssociatedUsers.Any(x => x.UserId == userId && !x.IsDeleted);
            response.IsAdmin = company.AssociatedUsers.Any(x =>
                x.UserId == userId &&
                (x.AssociatedUserType == AssociatedUserType.SuperAdmin || x.AssociatedUserType == AssociatedUserType.Admin) &&
                !x.IsDeleted);
        }
        private void SetCompanyFilterStatusProperties(CompanyFilterResponse response, Guid userId, IEnumerable<CompanyClaimRequestDto> claimRequests, IEnumerable<CompanyFavouriteDto> favourites)
        {
            response.IsCompanyAlreadyExist = true;
            response.IsCompanyOpenToClaim = !response.AssociatedUsers.Any(x => x.AssociatedUserType == AssociatedUserType.Admin && !x.IsDeleted);
            // && !(response.AssociatedUsers.Count(x => x.AssociatedUserType != AssociatedUserType.SuperAdmin && !x.IsDeleted) > 0);
            response.IsCompanyAlreadyClaimedByUser = response.ClaimRequests.Any(x => x.RequestUserId == userId && x.Status == ClaimRequestStatus.Pending);
            response.IsPendingJoinRequestByUser = response.JoinRequests.Any(x => x.RequestUserId == userId && x.Status == JoinRequestStatus.Pending);
            response.IsUserAssociated = response.AssociatedUsers.Any(x => x.UserId == userId && !x.IsDeleted);
            response.IsAdmin = response.AssociatedUsers.Any(x =>
                x.UserId == userId &&
                (x.AssociatedUserType == AssociatedUserType.SuperAdmin || x.AssociatedUserType == AssociatedUserType.Admin) &&
                !x.IsDeleted);
            response.IsCompanyAlreadyClaimedByUser = claimRequests.Any(x => x.RequestUserId == userId && x.Status == ClaimRequestStatus.Pending);
            response.IsFavourite = favourites.Any(cr => cr.UserId == userId);
        }
        #endregion
    }
}