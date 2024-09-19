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
    public class InterestService : IInterestService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<InterestService> _logger;

        public InterestService(UserManagementDbContext context, IMapper mapper, ILogger<InterestService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResponse<InterestDto>> GetInterestsAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Getting interests from database");
                var interests = await _context.Interests.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Interests.CountAsync();
                var interestDtos = _mapper.Map<IEnumerable<InterestDto>>(interests);
                return new PagedResponse<InterestDto>(interestDtos, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting interests: {ex.Message}");
                throw new ApiException("Error retrieving interests", 500);
            }
        }

        public async Task<ApiResponse<InterestDto>> GetInterestByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Getting interest with ID {id}");
                var interest = await _context.Interests.FindAsync(id);
                if (interest == null)
                {
                    _logger.LogWarning($"Interest with ID {id} not found");
                    throw new ApiException("Interest not found", 404);
                }

                var interestDto = _mapper.Map<InterestDto>(interest);
                return new ApiResponse<InterestDto>(true, "Interest retrieved successfully", interestDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting interest with ID {id}: {ex.Message}");
                throw new ApiException("Error retrieving interest", 500);
            }
        }

        public async Task<ApiResponse<InterestDto>> CreateInterestAsync(InterestDto interestDto)
        {
            try
            {
                _logger.LogInformation("Creating a new interest");
                var interest = _mapper.Map<Interest>(interestDto);
                _context.Interests.Add(interest);
                await _context.SaveChangesAsync();

                var createdInterestDto = _mapper.Map<InterestDto>(interest);
                return new ApiResponse<InterestDto>(true, "Interest created successfully", createdInterestDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating interest: {ex.Message}");
                throw new ApiException("Error creating interest", 500);
            }
        }

        public async Task<ApiResponse<InterestDto>> UpdateInterestAsync(InterestDto interestDto)
        {
            try
            {
                _logger.LogInformation($"Updating interest with ID {interestDto.Id}");
                var interest = await _context.Interests.FindAsync(interestDto.Id);
                if (interest == null)
                {
                    _logger.LogWarning($"Interest with ID {interestDto.Id} not found");
                    throw new ApiException("Interest not found", 404);
                }

                _mapper.Map(interestDto, interest);
                await _context.SaveChangesAsync();

                var updatedInterestDto = _mapper.Map<InterestDto>(interest);
                return new ApiResponse<InterestDto>(true, "Interest updated successfully", updatedInterestDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating interest with ID {interestDto.Id}: {ex.Message}");
                throw new ApiException("Error updating interest", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteInterestAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting interest with ID {id}");
                var interest = await _context.Interests.FindAsync(id);
                if (interest == null)
                {
                    _logger.LogWarning($"Interest with ID {id} not found");
                    throw new ApiException("Interest not found", 404);
                }

                _context.Interests.Remove(interest);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Interest deleted successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting interest with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting interest", 500);
            }
        }
    }
}
