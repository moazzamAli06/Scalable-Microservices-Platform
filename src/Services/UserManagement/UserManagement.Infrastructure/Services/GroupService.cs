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
using UserManagement.Application.Common.Models.Group;

namespace UserManagement.Infrastructure.Services
{
    public class GroupService : IGroupService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GroupService> _logger;

        public GroupService(UserManagementDbContext context, IMapper mapper, ILogger<GroupService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<PagedResponse<GroupDto>>> GetGroupsAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Fetching groups");

                var paginatedList = await _context.Groups.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Interests.CountAsync();
                var groupDtos = _mapper.Map<IEnumerable<GroupDto>>(paginatedList);
                return new ApiResponse<PagedResponse<GroupDto>>(true, "Groups retrieved successfully", new PagedResponse<GroupDto>(groupDtos, pageNumber, pageSize, totalRecords));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching groups: {ex.Message}");
                throw new ApiException("Error fetching groups", 500);
            }
        }

        public async Task<ApiResponse<GroupDto>> GetGroupByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Fetching group with ID {id}");

                var group = await _context.Groups.SingleOrDefaultAsync(g => g.Id == id);

                if (group == null)
                {
                    _logger.LogWarning($"Group with ID {id} not found");
                    return new ApiResponse<GroupDto>(false, "Group not found", null);
                }

                var groupDto = _mapper.Map<GroupDto>(group);
                return new ApiResponse<GroupDto>(true, "Group retrieved successfully", groupDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching group with ID {id}: {ex.Message}");
                throw new ApiException("Error fetching group", 500);
            }
        }

        public async Task<ApiResponse<GroupDto>> CreateGroupAsync(GroupDto groupDto)
        {
            try
            {
                _logger.LogInformation("Creating group");

                var group = _mapper.Map<Group>(groupDto);
                _context.Groups.Add(group);
                await _context.SaveChangesAsync();

                var createdGroupDto = _mapper.Map<GroupDto>(group);
                return new ApiResponse<GroupDto>(true, "Group created successfully", createdGroupDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating group: {ex.Message}");
                throw new ApiException("Error creating group", 500);
            }
        }

        public async Task<ApiResponse<GroupDto>> UpdateGroupAsync(GroupDto groupDto)
        {
            try
            {
                _logger.LogInformation($"Updating group with ID {groupDto.Id}");

                var group = await _context.Groups.SingleOrDefaultAsync(g => g.Id == groupDto.Id);

                if (group == null)
                {
                    _logger.LogWarning($"Group with ID {groupDto.Id} not found");
                    return new ApiResponse<GroupDto>(false, "Group not found", null);
                }

                _mapper.Map(groupDto, group);
                await _context.SaveChangesAsync();

                var updatedGroupDto = _mapper.Map<GroupDto>(group);
                return new ApiResponse<GroupDto>(true, "Group updated successfully", updatedGroupDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating group with ID {groupDto.Id}: {ex.Message}");
                throw new ApiException("Error updating group", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteGroupAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting group with ID {id}");

                var group = await _context.Groups.SingleOrDefaultAsync(g => g.Id == id);

                if (group == null)
                {
                    _logger.LogWarning($"Group with ID {id} not found");
                    return new ApiResponse<bool>(false, "Group not found", false);
                }

                _context.Groups.Remove(group);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Group deleted successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting group with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting group", 500);
            }
        }
    }

}
