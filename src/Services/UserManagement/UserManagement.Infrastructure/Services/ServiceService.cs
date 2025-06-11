using AutoMapper;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Persistence;
using Microsoft.EntityFrameworkCore;
using UserManagement.Domain.Entities;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Models.Service;

namespace UserManagement.Infrastructure.Services
{
    public class ServiceService : IServiceService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ServiceService> _logger;

        public ServiceService(UserManagementDbContext context, IMapper mapper, ILogger<ServiceService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<PagedResponse<ServiceDto>>> GetServicesAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Fetching services");

                var paginatedList = await _context.Services.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Services.CountAsync();
                var serviceDtos = _mapper.Map<IEnumerable<ServiceDto>>(paginatedList);

                return new ApiResponse<PagedResponse<ServiceDto>>(true, "Services retrieved successfully", new PagedResponse<ServiceDto>(serviceDtos, pageNumber, pageSize, totalRecords));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching services: {ex.Message}");
                throw new ApiException("Error fetching services", 500);
            }
        }

        public async Task<ApiResponse<ServiceDto>> GetServiceByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Fetching service with ID {id}");

                var service = await _context.Services.SingleOrDefaultAsync(s => s.Id == id);

                if (service == null)
                {
                    _logger.LogWarning($"Service with ID {id} not found");
                    return new ApiResponse<ServiceDto>(false, "Service not found", null);
                }

                var serviceDto = _mapper.Map<ServiceDto>(service);
                return new ApiResponse<ServiceDto>(true, "Service retrieved successfully", serviceDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching service with ID {id}: {ex.Message}");
                throw new ApiException("Error fetching service", 500);
            }
        }

        public async Task<ApiResponse<ServiceDto>> CreateServiceAsync(ServiceDto serviceDto)
        {
            try
            {
                _logger.LogInformation("Creating service");

                var service = _mapper.Map<Service>(serviceDto);
                _context.Services.Add(service);
                await _context.SaveChangesAsync();

                var createdServiceDto = _mapper.Map<ServiceDto>(service);
                return new ApiResponse<ServiceDto>(true, "Service created successfully", createdServiceDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating service: {ex.Message}");
                throw new ApiException("Error creating service", 500);
            }
        }

        public async Task<ApiResponse<ServiceDto>> UpdateServiceAsync(ServiceDto serviceDto)
        {
            try
            {
                _logger.LogInformation($"Updating service with ID {serviceDto.Id}");

                var service = await _context.Services.SingleOrDefaultAsync(s => s.Id == serviceDto.Id);

                if (service == null)
                {
                    _logger.LogWarning($"Service with ID {serviceDto.Id} not found");
                    return new ApiResponse<ServiceDto>(false, "Service not found", null);
                }

                _mapper.Map(serviceDto, service);
                await _context.SaveChangesAsync();

                var updatedServiceDto = _mapper.Map<ServiceDto>(service);
                return new ApiResponse<ServiceDto>(true, "Service updated successfully", updatedServiceDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating service with ID {serviceDto.Id}: {ex.Message}");
                throw new ApiException("Error updating service", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteServiceAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting service with ID {id}");

                var service = await _context.Services.SingleOrDefaultAsync(s => s.Id == id);

                if (service == null)
                {
                    _logger.LogWarning($"Service with ID {id} not found");
                    return new ApiResponse<bool>(false, "Service not found", false);
                }

                _context.Services.Remove(service);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Service deleted successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting service with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting service", 500);
            }
        }
    }

}
