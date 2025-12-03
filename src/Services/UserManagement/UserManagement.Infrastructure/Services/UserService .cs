using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Common.Exceptions;
using Promentum.Shared.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Request.User;
using UserManagement.Application.Common.Models.Response.User;
using UserManagement.Application.Common.Models.User;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.IntegrationEvents;
using UserManagement.Infrastructure.IntegrationEvents.Events;
using UserManagement.Persistence;

namespace UserManagement.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly UserManagementDbContext _context;
        private readonly IStorageManagerService _storageManagerService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;
        private readonly IRedisUserManager _redisCache;
        private readonly IUserManagementIntegrationEventService _userManagementIntegrationEventService;

        public UserService(UserManagementDbContext context,
            IStorageManagerService storageManagerService,
            IMapper mapper, ILogger<UserService> logger,
            IRedisUserManager redis,
            IUserManagementIntegrationEventService userManagementIntegrationEventService)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _redisCache = redis;
            _storageManagerService = storageManagerService;
            _userManagementIntegrationEventService = userManagementIntegrationEventService;
        }

        public async Task<PagedResponse<UserReponse>> SearchUsersAsync(int pageNumber, int pageSize, string? query)
        {
            try
            {
                _logger.LogInformation("Searching users from database");
                var users = new List<User>();

                if (!string.IsNullOrEmpty(query))
                {
                    users = await _context.Users
                    .Where(u => u.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                u.Email.Contains(query, StringComparison.OrdinalIgnoreCase))
                    .ToListAsync();
                }
                else
                {
                    users = await _context.Users.ToListAsync();
                }


                var totalRecords = users.Count;
                var pagedUsers = users.Skip((pageNumber - 1) * pageSize).Take(pageSize);

                var usersList = _mapper.Map<IEnumerable<UserReponse>>(pagedUsers);
                
                usersList = usersList.OrderBy(u => u.Name);

                return new PagedResponse<UserReponse>(usersList, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while searching users: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorSearchUser, 500);
            }
        }
        public async Task<PagedResponse<UserReponse>> GetUsersAsync(int pageNumber, int pageSize)
        {
            try
            {
                var results = new List<UserReponse>();
                _logger.LogInformation("Getting users from database");
                var users = await _context.Users.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Users.CountAsync();
                //var result = _mapper.Map<IEnumerable<UserReponse>>(users);

                foreach (var item in users)
                {
                    var user = _mapper.Map<UserReponse>(item);
                    results.Add(user);

                }
                return new PagedResponse<UserReponse>(results.OrderBy(x => x.Name), pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting users: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetUser, 500);
            }
        }

        public async Task<IList<UserReponse>> GetUsersAsync()
        {
            try
            {
                var results = new List<UserReponse>();
                _logger.LogInformation("Getting users from database");
                var users = await _context.Users.ToListAsync();
                //var result = _mapper.Map<IEnumerable<UserReponse>>(users);

                foreach (var item in users)
                {
                    var user = _mapper.Map<UserReponse>(item);
                    results.Add(user);

                }
                return results;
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
                var user = await _context.Users
                    .Include(u => u.CompanyFavourites)
                    .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
                if (user == null)
                {
                    _logger.LogWarning($"User with ID {id} not found");
                    throw new ApiException(ResponseMessages.UserNotFound, 404);
                }

                var result = _mapper.Map<UserReponse>(user);

                // Update cache with default position if available
                await UpdateCacheWithDefaultPosition(user.Id);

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

                if (user.Name != model.Name)
                {
                    var @event = new UpdateUserNameIntegrationEvent(user.Id.ToString(), user.Email, model.Name);

                    _logger.LogInformation("Going to save event along with status before publishing event");
                    await _userManagementIntegrationEventService.SaveEventAndIdentityContextChangesAsync(@event);

                    _logger.LogInformation("Going to publish event on after creating new interest in UserManagement");
                    await _userManagementIntegrationEventService.PublishThroughEventBusAsync(@event);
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

                if(model.Image != null && model.Image.Length > 0)
                {
                    var response = await this.UpdateProfileImage(user.Id, model.Image);
                    user.ImageUrl = response.Data;

                    await _context.SaveChangesAsync();
                }


                var cacheUserDto = new Promentum.Shared.utility.UserDto
                {
                    Id = user.Id,
                    Name = model.Name,
                    Email = model.Email,
                    Bio = model.Bio,
                    CreatedOn = user.CreatedOn,
                    ImageUrl = user.ImageUrl,
                    IsActive = user.IsActive,
                    ModifiedOn = user.ModifiedOn,
                    IsBusinessPartner = user.IsBusinessPartner,
                    ProfileImageVisibility = (Promentum.Shared.utility.Visibility)user.ProfileImageVisibility,
                    EmailVisibility = (Promentum.Shared.utility.Visibility)user.EmailVisibility,
                    PhoneNumberVisibility = (Promentum.Shared.utility.Visibility)user.PhoneNumberVisibility,
                    UserInterestVisibility = (Promentum.Shared.utility.Visibility)user.UserInterestVisibility
                };

                // Populate default position information
                var defaultAssociatedUser = await _context.AssociatedUsers
                    .Include(au => au.Company)
                    .FirstOrDefaultAsync(x => x.UserId == user.Id && x.IsDefault && !x.IsDeleted);

                if (defaultAssociatedUser != null && !string.IsNullOrEmpty(defaultAssociatedUser.Position))
                {
                    cacheUserDto.BusinessCompanyPosition = defaultAssociatedUser.Position;
                    cacheUserDto.BusinessCompanyName = defaultAssociatedUser.Company?.Name;
                    cacheUserDto.BusinessCompanyId = defaultAssociatedUser.CompanyId;
                }

                await _redisCache.UpdateUserAsync(cacheUserDto);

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
        public async Task<ApiResponse<bool>> UpdateSensitiveProfileFieldVisbility(Guid userId, SensitiveProfileFields sensitiveProfileFields, Application.Common.Models.User.Visibility status)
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

                var cacheUser = await _redisCache.GetUserAsync(userId);
                if (cacheUser != null)
                {
                    cacheUser.ProfileImageVisibility = (Promentum.Shared.utility.Visibility)user.ProfileImageVisibility;
                    cacheUser.EmailVisibility = (Promentum.Shared.utility.Visibility)user.EmailVisibility;
                    cacheUser.PhoneNumberVisibility = (Promentum.Shared.utility.Visibility)user.PhoneNumberVisibility;
                    cacheUser.UserInterestVisibility = (Promentum.Shared.utility.Visibility)user.UserInterestVisibility;
                    await _redisCache.UpdateUserAsync(cacheUser);
                }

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

                // Create integration event before deleting
                var userDeletedEvent = new UserDeletedIntegrationEvent(
                    user.Id.ToString(),
                    user.Email ?? string.Empty,
                    user.Name ?? string.Empty
                );

                // Remove user from context
                _context.Users.Remove(user);
                
                // Save event and user deletion in transaction
                await _userManagementIntegrationEventService.SaveEventAndIdentityContextChangesAsync(userDeletedEvent);
                
                await _redisCache.DeleteUserAsync(user.Id);

                // Publish event after successful deletion
                await _userManagementIntegrationEventService.PublishThroughEventBusAsync(userDeletedEvent);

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
                var cacheUser = await _redisCache.GetUserAsync(userId);
                if (cacheUser != null)
                {
                    cacheUser.ImageUrl = entity.ImageUrl;

                    await _redisCache.UpdateUserAsync(cacheUser);
                }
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
                var cacheUser = await _redisCache.GetUserAsync(userId);
                if (cacheUser != null)
                {
                    cacheUser.ImageUrl = null;

                    await _redisCache.UpdateUserAsync(cacheUser);
                }
                return await _context.SaveChangesAsync() > 0 ? new ApiResponse<bool>(true, "User profile image deleted.", true) : new ApiResponse<bool>(false, "Failed to delete image", false);
            }
            return new ApiResponse<bool>(false, "Failed to delete image", false);
        }

        private async Task UpdateCacheWithDefaultPosition(Guid userId)
        {
            try
            {
                // Find the default AssociatedUser for this user
                var defaultAssociatedUser = await _context.AssociatedUsers
                    .Include(au => au.Company)
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.IsDefault && !x.IsDeleted);

                var cacheUser = await _redisCache.GetUserAsync(userId);
                if (cacheUser != null)
                {
                    if (defaultAssociatedUser != null && !string.IsNullOrEmpty(defaultAssociatedUser.Position))
                    {
                        cacheUser.BusinessCompanyPosition = defaultAssociatedUser.Position;
                        cacheUser.BusinessCompanyName = defaultAssociatedUser.Company?.Name;
                        cacheUser.BusinessCompanyId = defaultAssociatedUser.CompanyId;
                    }
                    else
                    {
                        cacheUser.BusinessCompanyPosition = null;
                        cacheUser.BusinessCompanyName = null;
                        cacheUser.BusinessCompanyId = null;
                    }
                    await _redisCache.UpdateUserAsync(cacheUser);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update cache with default position for user {UserId}", userId);
                // Don't throw - cache update failure shouldn't break the main operation
            }
        }

    }
}
