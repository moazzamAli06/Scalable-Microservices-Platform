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
    public class IndustryService : IIndustryService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<IndustryService> _logger;

        public IndustryService(UserManagementDbContext context, IMapper mapper, ILogger<IndustryService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<PagedResponse<IndustryDto>>> GetIndustriesAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Fetching Industries");

                var paginatedList = await _context.Industry.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Industry.CountAsync();
                var IndustryDtos = _mapper.Map<IEnumerable<IndustryDto>>(paginatedList);
 
                return new ApiResponse<PagedResponse<IndustryDto>>(true, "Industry retrieved successfully", new PagedResponse<IndustryDto>(IndustryDtos, pageNumber, pageSize, totalRecords));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching Industries: {ex.Message}");
                throw new ApiException("Error fetching Industries", 500);
            }
        }

        public async Task<ApiResponse<IndustryDto>> GetIndustryByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Fetching Industry with ID {id}");

                var Industry = await _context.Industry.SingleOrDefaultAsync(e => e.Id == id);

                if (Industry == null)
                {
                    _logger.LogWarning($"Industry with ID {id} not found");
                    return new ApiResponse<IndustryDto>(false, "Industry not found", null);
                }

                var IndustryDto = _mapper.Map<IndustryDto>(Industry);
                return new ApiResponse<IndustryDto>(true, "Industry retrieved successfully", IndustryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching Industry with ID {id}: {ex.Message}");
                throw new ApiException("Error fetching Industry", 500);
            }
        }

        public async Task<ApiResponse<IndustryDto>> CreateIndustryAsync(IndustryDto IndustryDto)
        {
            try
            {
                _logger.LogInformation("Creating Industry");

                var Industry = _mapper.Map<Industry>(IndustryDto);
                _context.Industry.Add(Industry);
                await _context.SaveChangesAsync();

                var createdIndustryDto = _mapper.Map<IndustryDto>(Industry);
                return new ApiResponse<IndustryDto>(true, "Industry created successfully", createdIndustryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating Industry: {ex.Message}");
                throw new ApiException("Error creating Industry", 500);
            }
        }

        public async Task<ApiResponse<IndustryDto>> UpdateIndustryAsync(IndustryDto IndustryDto)
        {
            try
            {
                _logger.LogInformation($"Updating Industry with ID {IndustryDto.Id}");

                var Industry = await _context.Industry.SingleOrDefaultAsync(e => e.Id == IndustryDto.Id);

                if (Industry == null)
                {
                    _logger.LogWarning($"Industry with ID {IndustryDto.Id} not found");
                    return new ApiResponse<IndustryDto>(false, "Industry not found", null);
                }

                _mapper.Map(IndustryDto, Industry);
                await _context.SaveChangesAsync();

                var updatedIndustryDto = _mapper.Map<IndustryDto>(Industry);
                return new ApiResponse<IndustryDto>(true, "Industry updated successfully", updatedIndustryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating Industry with ID {IndustryDto.Id}: {ex.Message}");
                throw new ApiException("Error updating Industry", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteIndustryAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting Industry with ID {id}");

                var Industry = await _context.Industry.SingleOrDefaultAsync(e => e.Id == id);

                if (Industry == null)
                {
                    _logger.LogWarning($"Industry with ID {id} not found");
                    return new ApiResponse<bool>(false, "Industry not found", false);
                }

                _context.Industry.Remove(Industry);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Industry deleted successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting Industry with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting Industry", 500);
            }
        }
    }

}
