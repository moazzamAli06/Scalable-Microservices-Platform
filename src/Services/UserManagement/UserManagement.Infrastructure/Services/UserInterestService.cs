using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common.Models.UserInterest;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;

namespace UserManagement.Infrastructure.Services
{
    public class UserInterestService : IUserInterestService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UserInterestService> _logger;

        public UserInterestService(UserManagementDbContext context, IMapper mapper, ILogger<UserInterestService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<PagedResponse<UserInterestDto>> GetUserInterestsAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Getting user interests from database");
                var userInterests = await _context.UserInterests.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.UserInterests.CountAsync();
                var userInterestDtos = _mapper.Map<IEnumerable<UserInterestDto>>(userInterests);
                return new PagedResponse<UserInterestDto>(userInterestDtos, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting user interests: {ex.Message}");
                throw new ApiException("Error retrieving user interests", 500);
            }
        }

        public async Task<ApiResponse<UserInterestDto>> GetUserInterestByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Getting user interest with ID {id}");
                var userInterest = await _context.UserInterests.FirstOrDefaultAsync(x => x.InterestId == id);
                if (userInterest == null)
                {
                    _logger.LogWarning($"User interest with ID {id} not found");
                    throw new ApiException("User interest not found", 404);
                }

                var userInterestDto = _mapper.Map<UserInterestDto>(userInterest);
                return new ApiResponse<UserInterestDto>(true, "User interest retrieved successfully", userInterestDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting user interest with ID {id}: {ex.Message}");
                throw new ApiException("Error retrieving user interest", 500);
            }
        }
        public async Task<ApiResponse<IEnumerable<UserInterestDto>>> GetUserInterestByUserIdAsync(Guid userId)
        {
            try
            {
                _logger.LogInformation($"Getting user interest with userID {userId}");
                var userInterests = await _context.UserInterests.Where(x => x.UserId == userId).ToListAsync();
                if (userInterests == null)
                {
                    _logger.LogWarning($"User interest with userID {userId} not found");
                    throw new ApiException("User interest not found", 404);
                }

                var userInterestDtos = _mapper.Map<IEnumerable<UserInterestDto>>(userInterests);
                return new ApiResponse<IEnumerable<UserInterestDto>>(true, "User interests retrieved successfully", userInterestDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting user interest with userID {userId}: {ex.Message}");
                throw new ApiException("Error retrieving user interest", 500);
            }
        }
        public async Task<ApiResponse<UserInterestDto>> CreateUserInterestAsync(UserInterestDto userInterestDto)
        {
            try
            {
                _logger.LogInformation("Creating a new user user interest");
                var userInterest = _mapper.Map<UserInterest>(userInterestDto);
                _context.UserInterests.Add(userInterest);
                await _context.SaveChangesAsync();

                var createduserInterestDto = _mapper.Map<UserInterestDto>(userInterest);
                return new ApiResponse<UserInterestDto>(true, "User interest created successfully", createduserInterestDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating user interest: {ex.Message}");
                throw new ApiException("Error creating user interest", 500);
            }
        }
        public async Task<ApiResponse<UserInterestDto>> UpdateUserInterestAsync(UserInterestDto userInterestDto)
        {
            try
            {
                _logger.LogInformation($"Updating user interest with userID {userInterestDto.UserId} and interestId {userInterestDto.InterestId}");
                var userInterest = await _context.UserInterests.FirstOrDefaultAsync(x => x.UserId == userInterestDto.UserId && x.InterestId == userInterestDto.InterestId);
                if (userInterest == null)
                {
                    _logger.LogWarning($"User interest with userID {userInterestDto.UserId} and groupId {userInterestDto.InterestId}");
                    throw new ApiException("User interest not found", 404);
                }

                _mapper.Map(userInterestDto, userInterest);
                await _context.SaveChangesAsync();

                var updatedUserIntresetDto = _mapper.Map<UserInterestDto>(userInterest);
                return new ApiResponse<UserInterestDto>(true, "User interest updated successfully", updatedUserIntresetDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating user interest with userID {userInterestDto.UserId} and interestId {userInterestDto.InterestId}");
                throw new ApiException("Error updating user interest", 500);
            }
        }
        public async Task<ApiResponse<List<UserInterestDto>>> UpdateUserInterestsAsync(Guid userId, List<Guid> interestIds)
        {
            try
            {
                if (!interestIds.Any())
                {
                    _logger.LogWarning($"No user interests found with userID {userId}");
                    var records = await _context.UserInterests.Where(x => x.UserId == userId).ToListAsync();
                    _context.UserInterests.RemoveRange(records);
                    //throw new ApiException("No user interests found", 404);
                }

                _logger.LogInformation($"Updating user interests for userID {userId} with interestIds {string.Join(", ", interestIds)}");

                // Fetch all user interests matching the userId and interestIds
                var userInterests = await _context.UserInterests
                    .Where(x => x.UserId == userId && !interestIds.Contains(x.InterestId))
                    .ToListAsync();

                if(userInterests.Any()){
                    _context.UserInterests.RemoveRange(userInterests);
                }
                // Update each interest
                foreach (var userInterest in interestIds)
                {
                    if(!_context.UserInterests.Any(x =>x.InterestId == userInterest && x.UserId == userId)){
                        _context.UserInterests.Add(new UserInterest{UserId = userId, InterestId = userInterest});
                    }
                }

                await _context.SaveChangesAsync();

                // Map updated interests to DTOs
                var updatedUserInterestDtos = _mapper.Map<List<UserInterestDto>>(await _context.UserInterests.Where(x =>x.UserId == userId).ToListAsync());
                return new ApiResponse<List<UserInterestDto>>(true, "User interests updated successfully", updatedUserInterestDtos);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating user interests for userID {userId} with interestIds {string.Join(", ", interestIds)}");
                throw new ApiException("Error updating user interests", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteUserInterestAsync(Guid userId, Guid interestId)
        {
            try
            {
                _logger.LogInformation($"Deleting user interest with userID {userId} and interestId {interestId}");
                var userInterest = await _context.UserInterests.FirstOrDefaultAsync(x => x.UserId == userId && x.InterestId == interestId);
                if (userInterest == null)
                {
                    _logger.LogWarning($"User group with userID {userId} and interestId {interestId} not found");
                    throw new ApiException("User group not found", 404);
                }

                _context.UserInterests.Remove(userInterest);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "User interest deleted successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting user interest with userID {userId} and interestId {interestId}: {ex.Message}");
                throw new ApiException("Error deleting user interest", 500);
            }
        }
    }
}
