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
    public class ExpertyService : IExpertyService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ExpertyService> _logger;

        public ExpertyService(UserManagementDbContext context, IMapper mapper, ILogger<ExpertyService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<PagedResponse<ExpertyDto>>> GetExperitiesAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Fetching experities");

                var paginatedList = await _context.Experties.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Experties.CountAsync();
                var expertyDtos = _mapper.Map<IEnumerable<ExpertyDto>>(paginatedList);
 
                return new ApiResponse<PagedResponse<ExpertyDto>>(true, "Experties retrieved successfully", new PagedResponse<ExpertyDto>(expertyDtos, pageNumber, pageSize, totalRecords));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching experities: {ex.Message}");
                throw new ApiException("Error fetching experities", 500);
            }
        }

        public async Task<ApiResponse<ExpertyDto>> GetExpertyByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Fetching experty with ID {id}");

                var experty = await _context.Experties.SingleOrDefaultAsync(e => e.Id == id);

                if (experty == null)
                {
                    _logger.LogWarning($"Experty with ID {id} not found");
                    return new ApiResponse<ExpertyDto>(false, "Experty not found", null);
                }

                var expertyDto = _mapper.Map<ExpertyDto>(experty);
                return new ApiResponse<ExpertyDto>(true, "Experty retrieved successfully", expertyDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching experty with ID {id}: {ex.Message}");
                throw new ApiException("Error fetching experty", 500);
            }
        }

        public async Task<ApiResponse<ExpertyDto>> CreateExpertyAsync(ExpertyDto expertyDto)
        {
            try
            {
                _logger.LogInformation("Creating experty");

                var experty = _mapper.Map<Experty>(expertyDto);
                _context.Experties.Add(experty);
                await _context.SaveChangesAsync();

                var createdExpertyDto = _mapper.Map<ExpertyDto>(experty);
                return new ApiResponse<ExpertyDto>(true, "Experty created successfully", createdExpertyDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating experty: {ex.Message}");
                throw new ApiException("Error creating experty", 500);
            }
        }

        public async Task<ApiResponse<ExpertyDto>> UpdateExpertyAsync(ExpertyDto expertyDto)
        {
            try
            {
                _logger.LogInformation($"Updating experty with ID {expertyDto.Id}");

                var experty = await _context.Experties.SingleOrDefaultAsync(e => e.Id == expertyDto.Id);

                if (experty == null)
                {
                    _logger.LogWarning($"Experty with ID {expertyDto.Id} not found");
                    return new ApiResponse<ExpertyDto>(false, "Experty not found", null);
                }

                _mapper.Map(expertyDto, experty);
                await _context.SaveChangesAsync();

                var updatedExpertyDto = _mapper.Map<ExpertyDto>(experty);
                return new ApiResponse<ExpertyDto>(true, "Experty updated successfully", updatedExpertyDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating experty with ID {expertyDto.Id}: {ex.Message}");
                throw new ApiException("Error updating experty", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteExpertyAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting experty with ID {id}");

                var experty = await _context.Experties.SingleOrDefaultAsync(e => e.Id == id);

                if (experty == null)
                {
                    _logger.LogWarning($"Experty with ID {id} not found");
                    return new ApiResponse<bool>(false, "Experty not found", false);
                }

                _context.Experties.Remove(experty);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Experty deleted successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting experty with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting experty", 500);
            }
        }
    }

}
