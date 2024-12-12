using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Common.Exceptions;
using Promentum.Shared.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos;
using UserManagement.Application.Common.Dtos.Request;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;

namespace UserManagement.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly UserManagementDbContext _context;
        private readonly IStorageManagerService _storageManagerService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(UserManagementDbContext context,
            IStorageManagerService storageManagerService,
            IMapper mapper, ILogger<UserService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _storageManagerService = storageManagerService;
        }

        public async Task<PagedResponse<UserReponse>> GetUsersAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Getting users from database");
                var users = await _context.Users.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Users.CountAsync();
                var result = _mapper.Map<IEnumerable<UserReponse>>(users);
                return new PagedResponse<UserReponse>(result, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting users: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetUser, 500);
            }
        }

        public async Task<ApiResponse<UserReponse>> GetUserByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Getting user with ID {id}");
                var user = await _context.Users.Include(x => x.Companies).FirstOrDefaultAsync(x =>x.Id == id);
                if (user == null)
                {
                    _logger.LogWarning($"User with ID {id} not found");
                    throw new ApiException(ResponseMessages.UserNotFound, 404);
                }

                var result = _mapper.Map<UserReponse>(user);
                result.BusinessCompanyId = user.Companies.FirstOrDefault(x => x.CompanyType == Domain.Entities.CompanyType.Business)?.Id;
                result.HoldingCompanyId = user.Companies.FirstOrDefault(x => x.CompanyType == Domain.Entities.CompanyType.Holding)?.Id;

                return new ApiResponse<UserReponse>(true, ResponseMessages.UserGetSuccessfully, result);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting user with ID {id}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetUser, 500);
            }
        }

        public async Task<ApiResponse<UserReponse>> CreateUserAsync(UserRequest model)
        {
            try
            {
                _logger.LogInformation("Creating a new user");
                var user = _mapper.Map<User>(model);
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var createdUserDto = _mapper.Map<UserReponse>(user);
                return new ApiResponse<UserReponse>(true, ResponseMessages.UserCreatedSuccessfully, createdUserDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating user: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorCreatingUser, 500);
            }
        }

        public async Task<ApiResponse<UserReponse>> UpdateUserAsync(UserRequest model)
        {
            try
            {
                _logger.LogInformation($"Updating user with ID {model.Id}");
                var user = await _context.Users.FindAsync(model.Id);
                if (user == null)
                {
                    _logger.LogWarning($"User with ID {model.Id} not found");
                    throw new ApiException(ResponseMessages.UserNotFound, 404);
                }

                user.Name = model.Name;
                user.Email = model.Email;
                user.PhoneNumber = model.PhoneNumber;
                user.Bio = model.Bio;
                user.LinkedInUrl = model.LinkedInUrl;
                user.InstaUrl = model.InstaUrl;
                user.TwitterUrl = model.TwitterUrl;
                user.FacebookUrl = model.FacebookUrl;
                user.Headline = model.Headline;
                user.ModifiedOn = DateTime.UtcNow;
                user.ModifiedBy = model.Id;

                await _context.SaveChangesAsync();

                var result = _mapper.Map<UserReponse>(user);
                return new ApiResponse<UserReponse>(true, ResponseMessages.UserUpdatedSuccessfully, result);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating user with ID {model.Id}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorUpdatingUser, 500);
            }
        }
        public async Task<ApiResponse<bool>> UpdateSensitiveProfileFieldVisbility(Guid userId, SensitiveProfileFields sensitiveProfileFields, Application.Common.Dtos.Visibility status)
        {
            try
            {
                _logger.LogInformation($"Updating user email visibility with userId {userId}");
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning($"User with userID {userId} not found");
                    throw new ApiException(ResponseMessages.UserNotFound, 404);
                }

                switch (sensitiveProfileFields)
                {
                    case SensitiveProfileFields.Email:
                        user.EmailVisibility = (Domain.Entities.Visibility)status;
                        break;
                    case SensitiveProfileFields.PhoneNumber:
                        user.PhoneNumberVisibility = (Domain.Entities.Visibility)status;
                        break;
                    case SensitiveProfileFields.ProfileImage:
                        user.ProfileImageVisibility = (Domain.Entities.Visibility)status;
                        break;
                    case SensitiveProfileFields.UserInterests:
                        user.UserInterestVisibility = (Domain.Entities.Visibility)status;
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
                    throw new ApiException(ResponseMessages.UserNotFound, 404);
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, ResponseMessages.UserDeletedSuccessfully, true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting user with ID {id}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorDeletingUser, 500);
            }
        }

        public async Task<ApiResponse<string>> UpdateProfileImage(Guid userId, IFormFile? image)
        {
            _logger.LogInformation($"Going to upload image for userId = {userId}");

            try
            {
                // Check if the user exists
                var entity = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
                if (entity == null)
                {
                    _logger.LogWarning($"User with ID {userId} not found");
                    return new ApiResponse<string>(false, "User not found", null);
                }

                // Check if the image is provided
                if (image == null)
                    return new ApiResponse<string>(false, "Image file not provided", null);

                string fullPath = FilePathSettings.GetUserProfileImagePath(userId.ToString(), image.FileName);

                // Upload image and get URL
                string url = string.IsNullOrEmpty(entity.ImageUrl) ? await _storageManagerService.UploadImageAndGetUrl(image, fullPath) : await _storageManagerService.UpdateImageAndGetUrl(entity.ImageUrl, image, fullPath);

                if (string.IsNullOrEmpty(url))
                {
                    _logger.LogError("Failed to upload image, received empty URL");
                    return new ApiResponse<string>(false, "Failed to upload image", null);
                }

                // Update user's image URL and save changes
                entity.ImageUrl = url;
                await _context.SaveChangesAsync();

                return new ApiResponse<string>(true, "Profile image updated successfully", url);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the profile image");
                throw new ApiException("An error occurred while updating the profile image", 500);
            }
        }

        public async Task<ApiResponse<bool>> RemoveImage(Guid userId)
        {
            _logger.LogInformation($"Going to delelte image for user profile");
            var entity = await _context.Users.FirstAsync(x => x.Id == userId);

            if (entity != null)
            {
                entity.ImageUrl = await _storageManagerService.DeleteImage(entity.ImageUrl) == true ? string.Empty : entity.ImageUrl;

                return await _context.SaveChangesAsync() > 0 ? new ApiResponse<bool>(true, "User profile image deleted.", true) : new ApiResponse<bool>(false, "Failed to delete image", false);
            }
            return new ApiResponse<bool>(false, "Failed to delete image", false);
        }

    }
}
