using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;

namespace UserManagement.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly UserManagementDbContext _context;
        //private readonly IStorageManagerService _storageManagerService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(UserManagementDbContext context,
            //IStorageManagerService storageManagerService, 
            IMapper mapper, ILogger<UserService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            //_storageManagerService = storageManagerService;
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

        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(Guid id)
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
        public async Task<ApiResponse<bool>> UpdateSensitiveProfileFieldVisbility(Guid userId, SensitiveProfileFields sensitiveProfileFields, bool status)
        {
            try
            {
                _logger.LogInformation($"Updating user email visibility with userId {userId}");
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning($"User with userID {userId} not found");
                    throw new ApiException("User not found", 404);
                }

                switch (sensitiveProfileFields)
                {
                    case SensitiveProfileFields.Email:
                        user.IsEmailVisible = status;
                        break;
                    case SensitiveProfileFields.PhoneNumber:
                        user.IsPhoneNumberVisible = status;
                        break;
                    case SensitiveProfileFields.SocailMediaUrl:
                        user.IsSocialMediaUrlVisible = status; 
                        break;
                }

                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, $"Profile field {sensitiveProfileFields} visibility updated", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating user profile field {sensitiveProfileFields} visibility with userID {userId}: {ex.Message}");
                throw new ApiException("Error visibility updated user profile field", 500);
            }
        }
        public async Task<ApiResponse<bool>> DeleteUserAsync(Guid id)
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

        public async Task<ApiResponse<string>> UpdateProfileImage(Guid userId, IFormFile? image)
        {
            _logger.LogInformation($"Going to upload image for userId = {userId}");

            try
            {
                // Check if the image is provided
                if (image == null)
                    return new ApiResponse<string>(false, "Image file not provided", null);

                //// Upload image and get URL
                //var url = await _storageManagerService.UploadImageAndGetUrl(image);

                //if (string.IsNullOrEmpty(url))
                //{
                //    _logger.LogError("Failed to upload image, received empty URL");
                //    return new ApiResponse<string>(false, "Failed to upload image", null);
                //}

                //// Check if the user exists
                //var entity = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
                //if (entity == null)
                //{
                //    _logger.LogWarning($"User with ID {userId} not found");
                //    return new ApiResponse<string>(false, "User not found", null);
                //}

                //// Update user's image URL and save changes
                //entity.ImageUrl = url;
                //await _context.SaveChangesAsync();

                return new ApiResponse<string>(true, "Profile image updated successfully", string.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the profile image");
                throw new ApiException("An error occurred while updating the profile image", 500);
            }
        }

        public async Task<bool> RemoveImage(Guid userId)
        {
            _logger.LogInformation($"Going to delelte image for company");
            //var entity = await _context.Users.FirstAsync(x => x.Id == userId);

            //if (entity != null)
            //{
            //    entity.ImageUrl = await _storageManagerService.DeleteImage(entity.ImageUrl) == true ? string.Empty : entity.ImageUrl;

            //    return await _context.SaveChangesAsync() > 0 ? true : false;
            //}
            return false;
        }

    }
}
