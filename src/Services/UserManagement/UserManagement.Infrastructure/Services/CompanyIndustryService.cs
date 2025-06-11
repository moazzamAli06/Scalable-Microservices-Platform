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

namespace UserManagement.Infrastructure.Services
{
    public class CompanyIndustriesService : ICompanyIndustryService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyIndustriesService> _logger;

        public CompanyIndustriesService(UserManagementDbContext context, IMapper mapper, ILogger<CompanyIndustriesService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<CompanyIndustryDto>>> GetAllByCompanyIdAsync(Guid companyId)
        {
            try
            {
                _logger.LogInformation($"Getting Industry based on companyId {companyId}");
                var CompanyIndustries = await _context.CompanyIndustries.Where(x => x.CompanyId == companyId).ToListAsync();
                if (CompanyIndustries == null)
                {
                    _logger.LogWarning($"Company Industry with companyId {companyId} not found");
                    throw new ApiException("Company Industry not found", 404);
                }

                var CompanyIndustryDtos = _mapper.Map<IEnumerable<CompanyIndustryDto>>(CompanyIndustries);
                return new ApiResponse<IEnumerable<CompanyIndustryDto>>(true, "Company Industry retrieved successfully", CompanyIndustryDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company Industry by companyId {companyId}: {ex.Message}");
                throw new ApiException("Error retrieving company Industry", 500);
            }
        }

        public async Task<ApiResponse<CompanyIndustryDto>> GetCompanyIndustriesByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Getting company Industry with IndustryID {id}");
                var CompanyIndustries = await _context.CompanyIndustries.FirstOrDefaultAsync(x => x.IndustryId == id);
                if (CompanyIndustries == null)
                {
                    _logger.LogWarning($"Company Industry with IndustryID {id} not found");
                    throw new ApiException("Company Industry not found", 404);
                }

                var CompanyIndustryDto = _mapper.Map<CompanyIndustryDto>(CompanyIndustries);
                return new ApiResponse<CompanyIndustryDto>(true, "Company Industry retrieved successfully", CompanyIndustryDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting Company Industry with IndustryID {id}: {ex.Message}");
                throw new ApiException("Error retrieving company Industry", 500);
            }
        }
        public async Task<ApiResponse<IEnumerable<CompanyIndustryDto>>> GetCompanyIndustriesByCompanyIdAsync(Guid companyId)
        {
            try
            {
                _logger.LogInformation($"Getting company Industry with companyID {companyId}");
                var CompanyIndustries = await _context.CompanyIndustries.Where(x => x.CompanyId == companyId).ToListAsync();
                if (CompanyIndustries == null)
                {
                    _logger.LogWarning($"Company Industry with companyID {companyId} not found");
                    throw new ApiException("Company Industry not found", 404);
                }

                var CompanyIndustryDtos = _mapper.Map<IEnumerable<CompanyIndustryDto>>(CompanyIndustries);
                return new ApiResponse<IEnumerable<CompanyIndustryDto>>(true, "Company Industrys retrieved successfully", CompanyIndustryDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting Company Industry with companyId {companyId}: {ex.Message}");
                throw new ApiException("Error retrieving Company Industry", 500);
            }
        }
        public async Task<ApiResponse<CompanyIndustryDto>> CreateCompanyIndustriesAsync(CompanyIndustryDto CompanyIndustryDto)
        {
            try
            {
                _logger.LogInformation("Creating a new company Industry");
                var CompanyIndustries = _mapper.Map<CompanyIndustry>(CompanyIndustryDto);
                _context.CompanyIndustries.Add(CompanyIndustries);
                await _context.SaveChangesAsync();

                var createdCompanyIndustryDto = _mapper.Map<CompanyIndustryDto>(CompanyIndustries);
                return new ApiResponse<CompanyIndustryDto>(true, "Company Industry created successfully", createdCompanyIndustryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating company Industry: {ex.Message}");
                throw new ApiException("Error creating company Industry", 500);
            }
        }

        public async Task<ApiResponse<CompanyIndustryDto>> UpdateCompanyIndustriesAsync(CompanyIndustryDto CompanyIndustryDto)
        {
            try
            {
                _logger.LogInformation($"Updating company Industry with companyId {CompanyIndustryDto.CompanyId} and IndustryId {CompanyIndustryDto.IndustryId}");
                var CompanyIndustries = await _context.CompanyIndustries.FirstOrDefaultAsync(x => x.CompanyId == CompanyIndustryDto.CompanyId && x.IndustryId == CompanyIndustryDto.IndustryId);
                if (CompanyIndustries == null)
                {
                    _logger.LogWarning($"company Industry with companyId  {CompanyIndustryDto.CompanyId}  and IndustryId {CompanyIndustryDto.IndustryId}");
                    throw new ApiException("Company Industry not found", 404);
                }

                _mapper.Map(CompanyIndustryDto, CompanyIndustries);
                await _context.SaveChangesAsync();

                var updatedCompanyIndustryDto = _mapper.Map<CompanyIndustryDto>(CompanyIndustries);
                return new ApiResponse<CompanyIndustryDto>(true, "Company Industryupdated successfully", updatedCompanyIndustryDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating company Industry with companyId {CompanyIndustryDto.CompanyId} and IndustryId {CompanyIndustryDto.IndustryId}");
                throw new ApiException("Error updating company Industry", 500);
            }
        }
        public async Task<ApiResponse<List<CompanyIndustryDto>>> UpdateCompanyIndustriesAsync(Guid companyId, List<Guid> IndustryIds)
        {
            try
            {
                if (!IndustryIds.Any())
                {
                    _logger.LogWarning($"No company Industry found with companyId {companyId}");
                    throw new ApiException("No company Industry found", 404);
                }

                _logger.LogInformation($"Updating company Industry for companyId {companyId} with IndustryIds {string.Join(", ", IndustryIds)}");

                // Fetch all company Industry matching the userId and IndustryIds
                var CompanyIndustries = await _context.CompanyIndustries
                    .Where(x => x.CompanyId == companyId && !IndustryIds.Contains(x.IndustryId))
                    .ToListAsync();

                if (CompanyIndustries.Any())
                {
                    _context.CompanyIndustries.RemoveRange(CompanyIndustries);
                }
                // Update each interest
                foreach (var item in IndustryIds)
                {
                    if (!_context.CompanyIndustries.Any(x => x.IndustryId == item))
                    {
                        _context.CompanyIndustries.Add(new CompanyIndustry { CompanyId = companyId, IndustryId = item });
                    }
                }

                await _context.SaveChangesAsync();

                // Map updated interests to DTOs
                var updatedCompanyIndustryDtos = _mapper.Map<List<CompanyIndustryDto>>(await _context.CompanyIndustries.Where(x => x.CompanyId == companyId).ToListAsync());
                return new ApiResponse<List<CompanyIndustryDto>>(true, "Company Industry updated successfully", updatedCompanyIndustryDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating  for companyId {companyId} with IndustryIds {string.Join(", ", IndustryIds)}");
                throw new ApiException("Error updating company Industry", 500);
            }
        }
        public async Task<ApiResponse<bool>> DeleteCompanyIndustriesAsync(Guid userId, Guid IndustryId)
        {
            try
            {
                _logger.LogInformation($"Deleting company Industry with companyId {userId} and IndustryId {IndustryId}");
                var CompanyIndustries = await _context.CompanyIndustries.FirstOrDefaultAsync(x => x.CompanyId == userId && x.IndustryId == IndustryId);
                if (CompanyIndustries == null)
                {
                    _logger.LogWarning($"Company Industry with userID {userId} and IndustryId {IndustryId} not found");
                    throw new ApiException("Company Industry not found", 404);
                }

                _context.CompanyIndustries.Remove(CompanyIndustries);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Company Industry deleted successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting company Industry with userID {userId} and IndustryId {IndustryId}: {ex.Message}");
                throw new ApiException("Error deleting company Industry", 500);
            }
        }
    }

}
