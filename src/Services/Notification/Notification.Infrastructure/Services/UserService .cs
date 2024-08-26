using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Notification.Application.Common.Contracts;
using Notification.Application.Common.Dtos;
using Notification.Application.Common.Dtos.Response;
using Notification.Domain.Entities;
using Notification.Persistence;
using Notification.Application.Common.Dtos.Response;

namespace UserManagement.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly NotificationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(NotificationDbContext context, IMapper mapper, ILogger<UserService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResponse<UserDto>> GetUsersAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Getting users from database");
                var users = await _context.Users.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Users.CountAsync();
                var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
                return new PagedResponse<UserDto>(userDtos, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting users: {ex.Message}");
                throw new ApiException("Error retrieving users", 500);
            }
        }

        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation($"Getting user with ID {id}");
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    _logger.LogWarning($"User with ID {id} not found");
                    throw new ApiException("User not found", 404);
                }

                var userDto = _mapper.Map<UserDto>(user);
                return new ApiResponse<UserDto>(true, "User retrieved successfully", userDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting user with ID {id}: {ex.Message}");
                throw new ApiException("Error retrieving user", 500);
            }
        }

        public async Task<ApiResponse<UserDto>> CreateUserAsync(UserDto userDto)
        {
            try
            {
                _logger.LogInformation("Creating a new user");
                var user = _mapper.Map<User>(userDto);
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var createdUserDto = _mapper.Map<UserDto>(user);
                return new ApiResponse<UserDto>(true, "User created successfully", createdUserDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating user: {ex.Message}");
                throw new ApiException("Error creating user", 500);
            }
        }

        public async Task<ApiResponse<UserDto>> UpdateUserAsync(UserDto userDto)
        {
            try
            {
                _logger.LogInformation($"Updating user with ID {userDto.Id}");
                var user = await _context.Users.FindAsync(userDto.Id);
                if (user == null)
                {
                    _logger.LogWarning($"User with ID {userDto.Id} not found");
                    throw new ApiException("User not found", 404);
                }

                _mapper.Map(userDto, user);
                await _context.SaveChangesAsync();

                var updatedUserDto = _mapper.Map<UserDto>(user);
                return new ApiResponse<UserDto>(true, "User updated successfully", updatedUserDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating user with ID {userDto.Id}: {ex.Message}");
                throw new ApiException("Error updating user", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteUserAsync(int id)
        {
            try
            {
                _logger.LogInformation($"Deleting user with ID {id}");
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    _logger.LogWarning($"User with ID {id} not found");
                    throw new ApiException("User not found", 404);
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "User deleted successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting user with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting user", 500);
            }
        }
    }
}
