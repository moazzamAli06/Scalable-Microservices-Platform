using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.User;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;

namespace UserManagement.Infrastructure.Services;

public class CompanyServicesService : ICompanyServicesService
{
    private readonly UserManagementDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CompanyServicesService> _logger;

    public CompanyServicesService(UserManagementDbContext context, IMapper mapper, ILogger<CompanyServicesService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResponse<CompanyServiceDto>> GetCompanyServicesAsync(int pageNumber, int pageSize)
    {
        try
        {
            _logger.LogInformation("Getting company services from database");
            var companyServices = await _context.CompanyServices.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            var totalRecords = await _context.CompanyServices.CountAsync();
            var companyServiceDtos = _mapper.Map<IEnumerable<CompanyServiceDto>>(companyServices);
            return new PagedResponse<CompanyServiceDto>(companyServiceDtos, pageNumber, pageSize, totalRecords);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error occurred while getting company services: {ex.Message}");
            throw new ApiException("Error retrieving company services", 500);
        }
    }
  
    public async Task<ApiResponse<CompanyServiceDto>> GetCompanyServiceByIdAsync(Guid serviceId)
    {
        try
        {
            _logger.LogInformation($"Getting company service with serviceId {serviceId}");
            var companyService = await _context.CompanyServices.FirstOrDefaultAsync(x => x.ServiceId == serviceId);
            if (companyService == null)
            {
                _logger.LogWarning($"Company service with serviceId {serviceId} not found");
                throw new ApiException("Company service not found", 404);
            }

            var companyServiceDto = _mapper.Map<CompanyServiceDto>(companyService);
            return new ApiResponse<CompanyServiceDto>(true, "Company service retrieved successfully", companyServiceDto);
        }
        catch (ApiException ex)
        {
            throw ex; // Already handled
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error occurred while getting company service with serviceId {serviceId}: {ex.Message}");
            throw new ApiException("Error retrieving company service", 500);
        }
    }

    public async Task<ApiResponse<IEnumerable<CompanyServiceDto>>> GetCompanyServiceByUserIdAsync(Guid companyId)
    {
        try
        {
            _logger.LogInformation($"Getting user interest with companyId {companyId}");
            var companyServices = await _context.CompanyServices.Where(x => x.CompanyId == companyId).ToListAsync();
            if (companyServices == null)
            {
                _logger.LogWarning($"User interest with companyId {companyId} not found");
                throw new ApiException("User interest not found", 404);
            }

            var companyServiceDtos = _mapper.Map<IEnumerable<CompanyServiceDto>>(companyServices);
            return new ApiResponse<IEnumerable<CompanyServiceDto>>(true, "company services retrieved successfully", companyServiceDtos);
        }
        catch (ApiException ex)
        {
            throw ex; // Already handled
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error occurred while getting company services with companyId {companyId}: {ex.Message}");
            throw new ApiException("Error retrieving company service", 500);
        }
    }
    public async Task<ApiResponse<CompanyServiceDto>> CreateCompanyServiceAsync(CompanyServiceDto companyServiceDto)
    {
        try
        {
            _logger.LogInformation("Creating a new company service");
            var companyService = _mapper.Map<UserManagement.Domain.Entities.CompanyService>(companyServiceDto);
            _context.CompanyServices.Add(companyService);
            await _context.SaveChangesAsync();

            var createdCompanyServiceDto = _mapper.Map<CompanyServiceDto>(companyService);
            return new ApiResponse<CompanyServiceDto>(true, "Company service created successfully", createdCompanyServiceDto);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error occurred while creating company service: {ex.Message}");
            throw new ApiException("Error creating company service", 500);
        }
    }

    public async Task<ApiResponse<CompanyServiceDto>> UpdateCompanyServiceAsync(CompanyServiceDto companyServiceDto)
    {
        try
        {
            _logger.LogInformation($"Updating company service with companyId {companyServiceDto.CompanyId} and serviceId {companyServiceDto.ServiceId}");
            var companyService = await _context.CompanyServices.FirstOrDefaultAsync(x => x.CompanyId == companyServiceDto.CompanyId && x.ServiceId == companyServiceDto.ServiceId);
            if (companyService == null)
            {
                _logger.LogWarning($"Company service with companyId {companyServiceDto.CompanyId} and serviceId {companyServiceDto.ServiceId}");
                throw new ApiException("Company service not found", 404);
            }

            _mapper.Map(companyServiceDto, companyService);
            await _context.SaveChangesAsync();

            var updatedCompanyServiceDto = _mapper.Map<CompanyServiceDto>(companyService);
            return new ApiResponse<CompanyServiceDto>(true, "Company service updated successfully", updatedCompanyServiceDto);
        }
        catch (ApiException ex)
        {
            throw ex; // Already handled
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error occurred while updating company service with companyId {companyServiceDto.CompanyId} and serviceId {companyServiceDto.ServiceId}");
            throw new ApiException("Error updating company service", 500);
        }
    }
    public async Task<ApiResponse<List<CompanyServiceDto>>> UpdateCompanyServicesAsync(Guid companyId, List<Guid> serviceIds)
    {
        try
        {
            if (!serviceIds.Any())
            {
                _logger.LogWarning($"No Company services found with companyId {companyId}");
                throw new ApiException("No Company services found", 404);
            }

            _logger.LogInformation($"Updating Company servicess for companyId {companyId} with serviceIds {string.Join(", ", serviceIds)}");

            // Fetch all Company services matching the companyId and serviceIds
            var companyServices = await _context.CompanyServices
                .Where(x => x.CompanyId == companyId && !serviceIds.Contains(x.ServiceId))
                .ToListAsync();

            if (companyServices.Any())
            {
                _context.CompanyServices.RemoveRange(companyServices);
            }
            // Update each interest
            foreach (var item in serviceIds)
            {
                if (!_context.CompanyServices.Any(x => x.ServiceId == item))
                {
                    _context.CompanyServices.Add(new UserManagement.Domain.Entities.CompanyService { CompanyId = companyId, ServiceId = item });
                }
            }

            await _context.SaveChangesAsync();

            // Map updated interests to DTOs
            var updatedCompanyServiceDtos = _mapper.Map<List<CompanyServiceDto>>(await _context.CompanyServices.Where(x => x.CompanyId == companyId).ToListAsync());
            return new ApiResponse<List<CompanyServiceDto>>(true, "Company services updated successfully", updatedCompanyServiceDtos);
        }
        catch (ApiException ex)
        {
            throw ex; // Already handled
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error occurred while updating user interests for companyId {companyId} with serviceIds {string.Join(", ", serviceIds)}");
            throw new ApiException("Error updating user interests", 500);
        }
    }
    public async Task<ApiResponse<bool>> DeleteCompanyServiceAsync(Guid companyId, Guid serviceId)
    {
        try
        {
            _logger.LogInformation($"Deleting company service with useId {companyId} and serviceId {serviceId}");
            var companyService = await _context.CompanyServices.FirstOrDefaultAsync(x => x.CompanyId == companyId && x.ServiceId == serviceId);
            if (companyService == null)
            {
                _logger.LogWarning($"Company service with companyId {companyId} and serviceId {serviceId} not found");
                throw new ApiException("Company service not found", 404);
            }

            _context.CompanyServices.Remove(companyService);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Company service deleted successfully", true);
        }
        catch (ApiException ex)
        {
            throw ex; // Already handled
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error occurred while deleting company service with companyId {companyId} and serviceId {serviceId}: {ex.Message}");
            throw new ApiException("Error deleting company service", 500);
        }
    }
}