using AutoMapper;
using AutoMapper.Execution;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Polly.Caching;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.AssociatedUser;
using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.Response.Company;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;

namespace UserManagement.Infrastructure.Services
{
    public class AssociatedUserService : IAssociatedUserService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AssociatedUserService> _logger;
        private readonly IRedisUserManager _redisCache;

        public AssociatedUserService(UserManagementDbContext context, IMapper mapper, ILogger<AssociatedUserService> logger, IRedisUserManager redisCache)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _redisCache = redisCache;
        }

        public async Task<PagedResponse<AssociatedUserDto>> GetCompanyUsersAsync(Guid companyId, int pageNumber, int pageSize)
        {
            var company = await _context.Companies.Include(x => x.AssociatedUsers).Include(x => x.JoinRequests).FirstOrDefaultAsync(x => x.Id == companyId && !x.IsDeleted && x.IsActive);
            if (company == null)
            {
                return null;
            }
            IList<AssociatedUserDto> associatedUsers = company.AssociatedUsers
                .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.AssociatedUserType != AssociatedUserType.SuperAdmin)
                .Select(x => new AssociatedUserDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    CompanyId = x.CompanyId,
                    Position = x.Position,
                    AssociatedUserType = x.AssociatedUserType,
                    IsDefault = x.IsDefault,
                    CreatedBy = x.CreatedBy,
                    CreatedOn = x.CreatedOn,
                    IsDeleted = x.IsDeleted,
                    ModifiedBy = x.ModifiedBy,
                    ModifiedOn = x.ModifiedOn
                }).ToList();

            var requests = company.JoinRequests
             .Where(x => x.Status == JoinRequestStatus.Pending)
                .Select(x => new AssociatedUserDto
                {
                    UserId = x.RequestUserId,
                    CompanyId = x.CompanyId,
                        Position = null,
                    AssociatedUserType = AssociatedUserType.Pending,
                    CreatedOn = x.CreatedOn
                }).ToList();

            // Combine both lists
            var combined = associatedUsers.Concat(requests)
                .OrderBy(x => x.CreatedOn) // or by Status, Email, etc.
                .ToList();

            var totalRecords = combined.Count();

            return new PagedResponse<AssociatedUserDto>(_mapper.Map<IEnumerable<AssociatedUserDto>>(combined), pageNumber, pageSize, totalRecords);
        }
        public async Task<ApiResponse<bool>> AddAssociatedUserAsync(AssociatedUserDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto, nameof(dto));

            try
            {
                // Look for existing association (including deleted)
                var existingAssociation = await _context.AssociatedUsers
                    .FirstOrDefaultAsync(x => x.UserId == dto.UserId && x.CompanyId == dto.CompanyId)
                    .ConfigureAwait(false);

                if (existingAssociation != null)
                {
                    if (!existingAssociation.IsDeleted)
                    {
                        return new ApiResponse<bool>(false, "User is already associated with the company.", false);
                    }

                    // Reactivate soft-deleted record
                    existingAssociation.IsDeleted = false;
                    existingAssociation.ModifiedOn = DateTimeOffset.UtcNow;
                    existingAssociation.ModifiedBy = dto.CreatedBy ?? Guid.Empty;
                    existingAssociation.AssociatedUserType = dto.AssociatedUserType;
                    existingAssociation.Position = dto.Position ?? existingAssociation.Position;

                    _context.AssociatedUsers.Update(existingAssociation);
                    await _context.SaveChangesAsync().ConfigureAwait(false);

                    return new ApiResponse<bool>(true, "User re-associated successfully.", true);
                }

                // Create new association if no record exists
                var entity = _mapper.Map<AssociatedUser>(dto);
                entity.CreatedOn = DateTimeOffset.UtcNow;
                entity.IsDeleted = false;

                await _context.AssociatedUsers.AddAsync(entity).ConfigureAwait(false);
                await _context.SaveChangesAsync().ConfigureAwait(false);

                return new ApiResponse<bool>(true, "User associated successfully.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to associate user with company {CompanyId}.", dto.CompanyId);
                return new ApiResponse<bool>(false, "Error while associating user.", false);
            }
        }

        public async Task<ApiResponse<AssociatedUserDto>> UpdateAssociatedUserAsync(AssociatedUserDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto, nameof(dto));

            try
            {
                // Retrieve the existing user association
                if (await _context.AssociatedUsers
                    .AsNoTracking() // Improve performance by avoiding tracking
                    .FirstOrDefaultAsync(x => x.UserId == dto.UserId && x.CompanyId == dto.CompanyId && !x.IsDeleted) is not { } existingUser)
                {
                    return new ApiResponse<AssociatedUserDto>(false, "User is not associated with the company.", null);
                }

                // Update entity properties
                existingUser.AssociatedUserType = dto.AssociatedUserType;
                existingUser.IsDeleted = dto.IsDeleted;
                existingUser.Position = dto.Position ?? existingUser.Position;
                existingUser.IsDefault = dto.IsDefault;
                existingUser.ModifiedBy = dto.ModifiedBy ?? existingUser.ModifiedBy; // Preserve existing value if null
                existingUser.ModifiedOn = DateTimeOffset.UtcNow;

                // If setting as default, unset other defaults for this user
                if (dto.IsDefault)
                {
                    var otherDefaults = await _context.AssociatedUsers
                        .Where(x => x.UserId == dto.UserId && x.Id != existingUser.Id && x.IsDefault && !x.IsDeleted)
                        .ToListAsync();
                    foreach (var otherDefault in otherDefaults)
                    {
                        otherDefault.IsDefault = false;
                        _context.AssociatedUsers.Update(otherDefault);
                    }
                }

                // Explicitly mark entity as modified since AsNoTracking is used
                _context.AssociatedUsers.Update(existingUser);
                await _context.SaveChangesAsync();

                // Update cache if this is the default position
                if (existingUser.IsDefault)
                {
                    await UpdateUserCacheWithDefaultPosition(dto.UserId);
                }

                // Map to DTO
                var updatedDto = _mapper.Map<AssociatedUserDto>(existingUser);

                return new ApiResponse<AssociatedUserDto>(true, "User association updated successfully.", updatedDto);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, "Concurrency conflict while updating user association for UserId: {UserId}, CompanyId: {CompanyId}", dto.UserId, dto.CompanyId);
                return new ApiResponse<AssociatedUserDto>(false, "Concurrency conflict occurred while updating user association.", null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update user association for UserId: {UserId}, CompanyId: {CompanyId}", dto.UserId, dto.CompanyId);
                return new ApiResponse<AssociatedUserDto>(false, "Error while updating user association.", null);
            }
        }
        public async Task<ApiResponse<bool>> RemoveAssociationAsync(Guid currentUserId, Guid userId, Guid companyId)
        {
            try
            {
                // Step 1: Validate if the current user is a company admin
                //var isAdmin = await this.IsCompanyAdminAsync(companyId, currentUserId).ConfigureAwait(false);
                //if (!isAdmin)
                //{
                //    _logger.LogWarning("Unauthorized removal attempt by user {UserId} for company {CompanyId}", currentUserId, companyId);
                //    return new ApiResponse<bool>(false, "You are not authorized to remove this association.", false);
                //}

                // Step 2: Fetch the association from the database (or other store)
                var associations = await _context.AssociatedUsers.Where(x => x.UserId == userId && x.CompanyId == companyId && !x.IsDeleted).ToListAsync();
                if (associations == null)
                {
                    return new ApiResponse<bool>(false, "Association not found.", false);
                }

                // Step 3: Mark as deleted (soft delete) and update metadata
                foreach (var association in associations)
                {
                    association.IsDeleted = true;
                    association.ModifiedBy = currentUserId;
                    association.ModifiedOn = DateTimeOffset.UtcNow;
                    _context.AssociatedUsers.Update(association);
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("User {UserId} removed associated userId {AssociationId} from company {CompanyId}", currentUserId, userId, companyId);
                return new ApiResponse<bool>(true, "Association removed successfully.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to remove associated userId {AssociationId} for company {CompanyId}", userId, companyId);
                return new ApiResponse<bool>(false, "An error occurred while removing the association.", false);
            }
        }
        public async Task<bool> IsCompanyAdminAsync(Guid companyId, Guid userId)
        {
            var user = await _context.AssociatedUsers
                .FirstOrDefaultAsync(u => u.CompanyId == companyId && u.UserId == userId && !u.IsDeleted);

            return user != null && user.AssociatedUserType == AssociatedUserType.Admin;
        }

        public async Task<ApiResponse<bool>> SetDefaultPositionAsync(Guid associatedUserId, Guid userId)
        {
            try
            {
                // Verify the associated user belongs to the requesting user
                var associatedUser = await _context.AssociatedUsers
                    .FirstOrDefaultAsync(x => x.Id == associatedUserId && x.UserId == userId && !x.IsDeleted);

                if (associatedUser == null)
                {
                    return new ApiResponse<bool>(false, "Associated user record not found or you don't have permission.", false);
                }

                // Unset all other default positions for this user
                var allUserAssociations = await _context.AssociatedUsers
                    .Where(x => x.UserId == userId && !x.IsDeleted)
                    .ToListAsync();

                foreach (var association in allUserAssociations)
                {
                    association.IsDefault = false;
                }

                // Set the selected position as default
                associatedUser.IsDefault = true;

                await _context.SaveChangesAsync();

                // Update user cache with new default position
                await UpdateUserCacheWithDefaultPosition(userId);

                _logger.LogInformation("Default position set for user {UserId} on associated user {AssociatedUserId}", userId, associatedUserId);
                return new ApiResponse<bool>(true, "Default position updated successfully.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting default position for user {UserId}, associated user {AssociatedUserId}", userId, associatedUserId);
                return new ApiResponse<bool>(false, "Error setting default position.", false);
            }
        }

        private async Task UpdateUserCacheWithDefaultPosition(Guid userId)
        {
            try
            {
                // Find the default AssociatedUser for this user
                var defaultAssociatedUser = await _context.AssociatedUsers
                    .Include(au => au.Company)
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.IsDefault && !x.IsDeleted);

                var cacheUser = await _redisCache.GetUserAsync(userId);
                if (cacheUser != null)
                {
                    if (defaultAssociatedUser != null && !string.IsNullOrEmpty(defaultAssociatedUser.Position))
                    {
                        cacheUser.BusinessCompanyPosition = defaultAssociatedUser.Position;
                        cacheUser.BusinessCompanyName = defaultAssociatedUser.Company?.Name;
                        cacheUser.BusinessCompanyId = defaultAssociatedUser.CompanyId;
                    }
                    else
                    {
                        cacheUser.BusinessCompanyPosition = null;
                        cacheUser.BusinessCompanyName = null;
                        cacheUser.BusinessCompanyId = null;
                    }
                    await _redisCache.UpdateUserAsync(cacheUser);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update cache with default position for user {UserId}", userId);
                // Don't throw - cache update failure shouldn't break the main operation
            }
        }

    }

}
