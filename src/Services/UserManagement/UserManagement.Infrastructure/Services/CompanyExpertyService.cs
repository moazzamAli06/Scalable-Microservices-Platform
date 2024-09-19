using AutoMapper;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Application.Common.Dtos;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;
using Microsoft.EntityFrameworkCore;

namespace UserManagement.Infrastructure.Services
{
    public class CompanyExpertyService : ICompanyExpertyService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyExpertyService> _logger;

        public CompanyExpertyService(UserManagementDbContext context, IMapper mapper, ILogger<CompanyExpertyService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<CompanyExpertyDto>>> GetAllByCompanyIdAsync(Guid companyId)
        {
            try
            {
                _logger.LogInformation($"Getting experties based on companyId {companyId}");
                var companyExperties = await _context.CompanyExperties.Where(x => x.CompanyId == companyId).ToListAsync();
                if (companyExperties == null)
                {
                    _logger.LogWarning($"Company experties with companyId {companyId} not found");
                    throw new ApiException("Company experties not found", 404);
                }

                var companyExpertyDtos = _mapper.Map<IEnumerable<CompanyExpertyDto>>(companyExperties);
                return new ApiResponse<IEnumerable<CompanyExpertyDto>>(true, "Company experties retrieved successfully", companyExpertyDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company experties by companyId {companyId}: {ex.Message}");
                throw new ApiException("Error retrieving company experties", 500);
            }
        }

        public async Task<ApiResponse<CompanyExpertyDto>> GetCompanyExpertyByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Getting company experty with expertyID {id}");
                var companyExperty = await _context.CompanyExperties.FirstOrDefaultAsync(x => x.ExpertyId == id);
                if (companyExperty == null)
                {
                    _logger.LogWarning($"Company experty with expertyID {id} not found");
                    throw new ApiException("Company experty not found", 404);
                }

                var companyExpertyDto = _mapper.Map<CompanyExpertyDto>(companyExperty);
                return new ApiResponse<CompanyExpertyDto>(true, "Company experty retrieved successfully", companyExpertyDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting Company experty with expertyID {id}: {ex.Message}");
                throw new ApiException("Error retrieving company experty", 500);
            }
        }
        public async Task<ApiResponse<IEnumerable<CompanyExpertyDto>>> GetCompanyExpertyByCompanyIdAsync(Guid companyId)
        {
            try
            {
                _logger.LogInformation($"Getting company experties with companyID {companyId}");
                var companyExperties = await _context.CompanyExperties.Where(x => x.CompanyId == companyId).ToListAsync();
                if (companyExperties == null)
                {
                    _logger.LogWarning($"Company experties with companyID {companyId} not found");
                    throw new ApiException("Company experties not found", 404);
                }

                var companyExpertyDtos = _mapper.Map<IEnumerable<CompanyExpertyDto>>(companyExperties);
                return new ApiResponse<IEnumerable<CompanyExpertyDto>>(true, "Company expertys retrieved successfully", companyExpertyDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting Company experties with companyId {companyId}: {ex.Message}");
                throw new ApiException("Error retrieving Company experties", 500);
            }
        }
        public async Task<ApiResponse<CompanyExpertyDto>> CreateCompanyExpertyAsync(CompanyExpertyDto companyExpertyDto)
        {
            try
            {
                _logger.LogInformation("Creating a new company experty");
                var companyExperty = _mapper.Map<CompanyExperty>(companyExpertyDto);
                _context.CompanyExperties.Add(companyExperty);
                await _context.SaveChangesAsync();

                var createdCompanyExpertyDto = _mapper.Map<CompanyExpertyDto>(companyExperty);
                return new ApiResponse<CompanyExpertyDto>(true, "Company experty created successfully", createdCompanyExpertyDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating company experty: {ex.Message}");
                throw new ApiException("Error creating company experty", 500);
            }
        }

        public async Task<ApiResponse<CompanyExpertyDto>> UpdateCompanyExpertyAsync(CompanyExpertyDto companyExpertyDto)
        {
            try
            {
                _logger.LogInformation($"Updating company experty with companyId {companyExpertyDto.CompanyId} and expertyId {companyExpertyDto.ExpertyId}");
                var companyExperty = await _context.CompanyExperties.FirstOrDefaultAsync(x => x.CompanyId == companyExpertyDto.CompanyId && x.ExpertyId == companyExpertyDto.ExpertyId);
                if (companyExperty == null)
                {
                    _logger.LogWarning($"company experty with companyId  {companyExpertyDto.CompanyId}  and expertyId {companyExpertyDto.ExpertyId}");
                    throw new ApiException("Company experty not found", 404);
                }

                _mapper.Map(companyExpertyDto, companyExperty);
                await _context.SaveChangesAsync();

                var updatedCompanyExpertyDto = _mapper.Map<CompanyExpertyDto>(companyExperty);
                return new ApiResponse<CompanyExpertyDto>(true, "Company expertyupdated successfully", updatedCompanyExpertyDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating company experty with companyId {companyExpertyDto.CompanyId} and expertyId {companyExpertyDto.ExpertyId}");
                throw new ApiException("Error updating company experty", 500);
            }
        }
        public async Task<ApiResponse<List<CompanyExpertyDto>>> UpdateCompanyExpertiesAsync(Guid companyId, List<Guid> expertyIds)
        {
            try
            {
                if (!expertyIds.Any())
                {
                    _logger.LogWarning($"No company experty found with companyId {companyId}");
                    throw new ApiException("No company experty found", 404);
                }

                _logger.LogInformation($"Updating company experty for companyId {companyId} with expertyIds {string.Join(", ", expertyIds)}");

                // Fetch all company experty matching the userId and expertyIds
                var companyExperties = await _context.CompanyExperties
                    .Where(x => x.CompanyId == companyId && !expertyIds.Contains(x.ExpertyId))
                    .ToListAsync();

                if (companyExperties.Any())
                {
                    _context.CompanyExperties.RemoveRange(companyExperties);
                }
                // Update each interest
                foreach (var item in expertyIds)
                {
                    if (!_context.CompanyExperties.Any(x => x.ExpertyId == item))
                    {
                        _context.CompanyExperties.Add(new CompanyExperty { CompanyId = companyId, ExpertyId = item });
                    }
                }

                await _context.SaveChangesAsync();

                // Map updated interests to DTOs
                var updatedcompanyExpertyDtos = _mapper.Map<List<CompanyExpertyDto>>(await _context.CompanyExperties.Where(x => x.CompanyId == companyId).ToListAsync());
                return new ApiResponse<List<CompanyExpertyDto>>(true, "Company experty updated successfully", updatedcompanyExpertyDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating  for companyId {companyId} with expertyIds {string.Join(", ", expertyIds)}");
                throw new ApiException("Error updating company experty", 500);
            }
        }
        public async Task<ApiResponse<bool>> DeleteCompanyExpertyAsync(Guid userId, Guid expertyId)
        {
            try
            {
                _logger.LogInformation($"Deleting company experty with companyId {userId} and expertyId {expertyId}");
                var companyExperty = await _context.CompanyExperties.FirstOrDefaultAsync(x => x.CompanyId == userId && x.ExpertyId == expertyId);
                if (companyExperty == null)
                {
                    _logger.LogWarning($"Company experty with userID {userId} and expertyId {expertyId} not found");
                    throw new ApiException("Company experty not found", 404);
                }

                _context.CompanyExperties.Remove(companyExperty);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Company experty deleted successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting company experty with userID {userId} and expertyId {expertyId}: {ex.Message}");
                throw new ApiException("Error deleting company experty", 500);
            }
        }
    }

}
