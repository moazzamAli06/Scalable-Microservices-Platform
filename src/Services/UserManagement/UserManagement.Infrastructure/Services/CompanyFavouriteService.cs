using AutoMapper;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.CompanyFavourite;

namespace UserManagement.Infrastructure.Services
{
    public class CompanyFavouriteService : ICompanyFavouriteService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyFavouriteService> _logger;

        public CompanyFavouriteService(UserManagementDbContext context, IMapper mapper, ILogger<CompanyFavouriteService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<CompanyFavouriteDto>>> GetAllByUserIdAsync(Guid userId)
        {
            try
            {
                _logger.LogInformation($"Getting favourite companies based on userId {userId}");
                var CompanyFavourites = await _context.CompanyFavourites.Where(x => x.UserId == userId).ToListAsync();
                if (CompanyFavourites == null)
                {
                    _logger.LogWarning($"favourite companies based on userId {userId} not found");
                    throw new ApiException("favourite companies not found", 404);
                }

                var CompanyFavouriteDtos = _mapper.Map<IEnumerable<CompanyFavouriteDto>>(CompanyFavourites);
                return new ApiResponse<IEnumerable<CompanyFavouriteDto>>(true, "Company Industry retrieved successfully", CompanyFavouriteDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting favourite companies by userId {userId}: {ex.Message}");
                throw new ApiException("Error retrieving favourite companies", 500);
            }
        }
        public async Task<ApiResponse<CompanyFavouriteDto>> GetByCompanyIdAndUserIdAsync(Guid companyId, Guid userId)
        {
            try
            {
                _logger.LogInformation($"Getting company favourite for CompanyId {companyId} and UserId {userId}");

                var companyFavourite = await _context.CompanyFavourites
                    .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UserId == userId);

                if (companyFavourite == null)
                {
                    _logger.LogWarning($"Company favourite for CompanyId {companyId} and UserId {userId} not found");
                    return new ApiResponse<CompanyFavouriteDto>(false, "Company favourite found no record", null);
                }

                var companyFavouriteDto = _mapper.Map<CompanyFavouriteDto>(companyFavourite);
                return new ApiResponse<CompanyFavouriteDto>(true, "Company favourite retrieved successfully", companyFavouriteDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company favourite: {ex.Message}");
                throw new ApiException("Error retrieving company favourite", 500);
            }
        }
        public async Task<ApiResponse<CompanyFavouriteDto>> CreateCompanyFavouriteAsync(CompanyFavouriteDto CompanyFavouriteDto)
        {
            try
            {
                _logger.LogInformation("Creating a company favourite");
                var CompanyFavourite = _mapper.Map<CompanyFavourite>(CompanyFavouriteDto);
                _context.CompanyFavourites.Add(CompanyFavourite);
                await _context.SaveChangesAsync();

                var createdCompanyFavouriteDto = _mapper.Map<CompanyFavouriteDto>(CompanyFavourite);
                return new ApiResponse<CompanyFavouriteDto>(true, "Company favourite created successfully", createdCompanyFavouriteDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating company favourite: {ex.Message}");
                throw new ApiException("Error creating company favourite", 500);
            }
        }

        public async Task<ApiResponse<CompanyFavouriteDto>> UpdateCompanyFavouriteAsync(CompanyFavouriteDto companyFavouriteDto)
        {
            try
            {
                _logger.LogInformation($"Updating company favourite for CompanyId {companyFavouriteDto.CompanyId} and UserId {companyFavouriteDto.UserId}");

                var existingCompanyFavourite = await _context.CompanyFavourites
                    .FirstOrDefaultAsync(x => x.CompanyId == companyFavouriteDto.CompanyId && x.UserId == companyFavouriteDto.UserId);

                if (existingCompanyFavourite == null)
                {
                    _logger.LogWarning($"Company favourite for CompanyId {companyFavouriteDto.CompanyId} and UserId {companyFavouriteDto.UserId} not found");
                    throw new ApiException("Company favourite not found", 404);
                }

                _mapper.Map(companyFavouriteDto, existingCompanyFavourite);
                await _context.SaveChangesAsync();

                var updatedCompanyFavouriteDto = _mapper.Map<CompanyFavouriteDto>(existingCompanyFavourite);
                return new ApiResponse<CompanyFavouriteDto>(true, "Company favourite updated successfully", updatedCompanyFavouriteDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating company favourite: {ex.Message}");
                throw new ApiException("Error updating company favourite", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteCompanyFavouriteAsync(Guid companyId, Guid userId)
        {
            try
            {
                _logger.LogInformation($"Deleting company favourite for CompanyId {companyId} and UserId {userId}");

                var companyFavourite = await _context.CompanyFavourites
                    .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UserId == userId);

                if (companyFavourite == null)
                {
                    _logger.LogWarning($"Company favourite for CompanyId {companyId} and UserId {userId} not found");
                    throw new ApiException("Company favourite not found", 404);
                }

                _context.CompanyFavourites.Remove(companyFavourite);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Company favourite deleted successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting company favourite: {ex.Message}");
                throw new ApiException("Error deleting company favourite", 500);
            }
        }

    }

}
