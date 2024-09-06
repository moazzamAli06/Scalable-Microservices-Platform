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
    public class UserGroupService : IUserGroupService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UserGroupService> _logger;

        public UserGroupService(UserManagementDbContext context, IMapper mapper, ILogger<UserGroupService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResponse<UserGroupDto>> GetUserGroupsAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Getting user groups from database");
                var userGroups = await _context.UserGroups.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.UserGroups.CountAsync();
                var userGroupDtos = _mapper.Map<IEnumerable<UserGroupDto>>(userGroups);
                return new PagedResponse<UserGroupDto>(userGroupDtos, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting user groups: {ex.Message}");
                throw new ApiException("Error retrieving user groups", 500);
            }
        }

        public async Task<ApiResponse<UserGroupDto>> GetUserGroupByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Getting user group with ID {id}");
                var userGroup = await _context.UserGroups.FindAsync(id);
                if (userGroup == null)
                {
                    _logger.LogWarning($"User group with ID {id} not found");
                    throw new ApiException("User group not found", 404);
                }

                var userGroupDto = _mapper.Map<UserGroupDto>(userGroup);
                return new ApiResponse<UserGroupDto>(true, "User group retrieved successfully", userGroupDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting user group with ID {id}: {ex.Message}");
                throw new ApiException("Error retrieving user group", 500);
            }
        }

        public async Task<ApiResponse<UserGroupDto>> CreateUserGroupAsync(UserGroupDto userGroupDto)
        {
            try
            {
                _logger.LogInformation("Creating a new user group");
                var userGroup = _mapper.Map<UserGroup>(userGroupDto);
                _context.UserGroups.Add(userGroup);
                await _context.SaveChangesAsync();

                var createdUserGroupDto = _mapper.Map<UserGroupDto>(userGroup);
                return new ApiResponse<UserGroupDto>(true, "User group created successfully", createdUserGroupDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating user group: {ex.Message}");
                throw new ApiException("Error creating user group", 500);
            }
        }

        public async Task<ApiResponse<UserGroupDto>> UpdateUserGroupAsync(UserGroupDto userGroupDto)
        {
            try
            {
                _logger.LogInformation($"Updating user group with userID {userGroupDto.UserId} and groupId {userGroupDto.GroupId}");
                var userGroup = await _context.UserGroups.FirstOrDefaultAsync(x => x.UserId == userGroupDto.UserId && x.GroupId == userGroupDto.GroupId);
                if (userGroup == null)
                {
                    _logger.LogWarning($"User group with userID {userGroupDto.UserId} and groupId {userGroupDto.GroupId}");
                    throw new ApiException("User group not found", 404);
                }

                _mapper.Map(userGroupDto, userGroup);
                await _context.SaveChangesAsync();

                var updatedUserGroupDto = _mapper.Map<UserGroupDto>(userGroup);
                return new ApiResponse<UserGroupDto>(true, "User group updated successfully", updatedUserGroupDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating user group with userID {userGroupDto.UserId} and groupId {userGroupDto.GroupId}");
                throw new ApiException("Error updating user group", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteUserGroupAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting user group with ID {id}");
                var userGroup = await _context.UserGroups.FindAsync(id);
                if (userGroup == null)
                {
                    _logger.LogWarning($"User group with ID {id} not found");
                    throw new ApiException("User group not found", 404);
                }

                _context.UserGroups.Remove(userGroup);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "User group deleted successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting user group with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting user group", 500);
            }
        }
    }
}
