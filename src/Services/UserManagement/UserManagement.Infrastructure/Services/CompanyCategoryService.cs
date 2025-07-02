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
using UserManagement.Application.Common.Models.CompanyCategory;

namespace UserManagement.Infrastructure.Services
{
    public class CompanyCategoryService : ICompanyCategoryService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyCategoryService> _logger;

        public CompanyCategoryService(UserManagementDbContext context, IMapper mapper, ILogger<CompanyCategoryService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<CompanyCategoryDto>>> GetAllByCompanyIdAsync(Guid companyId)
        {
            try
            {
                _logger.LogInformation($"Getting categories based on companyId {companyId}");
                var CompanyCategories = await _context.CompanyCategories.Where(x => x.CompanyId == companyId).ToListAsync();
                if (CompanyCategories == null)
                {
                    _logger.LogWarning($"Company Category with companyId {companyId} not found");
                    throw new ApiException("Company Category not found", 404);
                }

                var CompanyCategoryDtos = _mapper.Map<IEnumerable<CompanyCategoryDto>>(CompanyCategories);
                return new ApiResponse<IEnumerable<CompanyCategoryDto>>(true, "Company Category retrieved successfully", CompanyCategoryDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company Category by companyId {companyId}: {ex.Message}");
                throw new ApiException("Error retrieving company Category", 500);
            }
        }
        public async Task<ApiResponse<List<CompanyCategoryDto>>> CreateCompanyCategoryAsync(Guid companyId, List<Guid> CategoryIds)
        {
            try
            {
                _logger.LogInformation("Creating a new company Category");

                if (!CategoryIds.Any())
                {
                    _logger.LogWarning($"No company Category found with companyId {companyId}");
                    throw new ApiException("No company Category found", 404);
                }

                foreach (var item in CategoryIds)
                {
                    if (!_context.CompanyCategories.Any(x => x.CategoryId == item))
                    {
                        _context.CompanyCategories.Add(new CompanyCategory { CompanyId = companyId, CategoryId = item });
                    }
                }

                await _context.SaveChangesAsync();

                // Map updated categories to DTOs
                var updatedCompanyCategoryDtos = _mapper.Map<List<CompanyCategoryDto>>(await _context.CompanyCategories.Where(x => x.CompanyId == companyId).ToListAsync());
                return new ApiResponse<List<CompanyCategoryDto>>(true, "Company Category updated successfully", updatedCompanyCategoryDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating company Category: {ex.Message}");
                throw new ApiException("Error creating company Category", 500);
            }
        }

        public async Task<ApiResponse<CompanyCategoryDto>> UpdateCompanyCategoriesAsync(CompanyCategoryDto CompanyCategoryDto)
        {
            try
            {
                _logger.LogInformation($"Updating company Category with companyId {CompanyCategoryDto.CompanyId} and CategoryId {CompanyCategoryDto.CategoryId}");
                var CompanyCategories = await _context.CompanyCategories.FirstOrDefaultAsync(x => x.CompanyId == CompanyCategoryDto.CompanyId && x.CategoryId == CompanyCategoryDto.CategoryId);
                if (CompanyCategories == null)
                {
                    _logger.LogWarning($"company Category with companyId  {CompanyCategoryDto.CompanyId}  and CategoryId {CompanyCategoryDto.CategoryId}");
                    throw new ApiException("Company Category not found", 404);
                }

                _mapper.Map(CompanyCategoryDto, CompanyCategories);
                await _context.SaveChangesAsync();

                var updatedCompanyCategoryDto = _mapper.Map<CompanyCategoryDto>(CompanyCategories);
                return new ApiResponse<CompanyCategoryDto>(true, "Company Categoryupdated successfully", updatedCompanyCategoryDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating company Category with companyId {CompanyCategoryDto.CompanyId} and CategoryId {CompanyCategoryDto.CategoryId}");
                throw new ApiException("Error updating company Category", 500);
            }
        }
        public async Task<ApiResponse<List<CompanyCategoryDto>>> UpdateCompanyCategoriesAsync(Guid companyId, List<Guid> CategoryIds)
        {
            try
            {
                if (!CategoryIds.Any())
                {
                    _logger.LogWarning($"No company Category found with companyId {companyId}");
                    throw new ApiException("No company Category found", 404);
                }

                _logger.LogInformation($"Updating company Category for companyId {companyId} with CategoryIds {string.Join(", ", CategoryIds)}");

                // Fetch all company Category matching the userId and CategoryIds
                var CompanyCategories = await _context.CompanyCategories
                    .Where(x => x.CompanyId == companyId && !CategoryIds.Contains(x.CategoryId))
                    .ToListAsync();

                if (CompanyCategories.Any())
                {
                    _context.CompanyCategories.RemoveRange(CompanyCategories);
                }
                // Update each interest
                foreach (var item in CategoryIds)
                {
                    if (!_context.CompanyCategories.Any(x => x.CategoryId == item))
                    {
                        _context.CompanyCategories.Add(new CompanyCategory { CompanyId = companyId, CategoryId = item });
                    }
                }

                await _context.SaveChangesAsync();

                // Map updated categories to DTOs
                var updatedCompanyCategoryDtos = _mapper.Map<List<CompanyCategoryDto>>(await _context.CompanyCategories.Where(x => x.CompanyId == companyId).ToListAsync());
                return new ApiResponse<List<CompanyCategoryDto>>(true, "Company Category updated successfully", updatedCompanyCategoryDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating  for companyId {companyId} with CategoryIds {string.Join(", ", CategoryIds)}");
                throw new ApiException("Error updating company Category", 500);
            }
        }
        public async Task<ApiResponse<bool>> DeleteCompanyCategoriesAsync(Guid userId, Guid CategoryId)
        {
            try
            {
                _logger.LogInformation($"Deleting company Category with companyId {userId} and CategoryId {CategoryId}");
                var CompanyCategories = await _context.CompanyCategories.FirstOrDefaultAsync(x => x.CompanyId == userId && x.CategoryId == CategoryId);
                if (CompanyCategories == null)
                {
                    _logger.LogWarning($"Company Category with userID {userId} and CategoryId {CategoryId} not found");
                    throw new ApiException("Company Category not found", 404);
                }

                _context.CompanyCategories.Remove(CompanyCategories);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Company Category deleted successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting company Category with userID {userId} and CategoryId {CategoryId}: {ex.Message}");
                throw new ApiException("Error deleting company Category", 500);
            }
        }
    }

}
