using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common.Models.UserGroup;

namespace UserManagement.Application.Common.Contracts
{
    public interface IUserGroupService
    {
        Task<PagedResponse<UserGroupDto>> GetUserGroupsAsync(int pageNumber, int pageSize);
        Task<ApiResponse<UserGroupDto>> GetUserGroupByIdAsync(Guid id);
        Task<ApiResponse<IEnumerable<UserGroupDto>>> GetUserGroupByUserIdAsync(Guid userId);
        Task<ApiResponse<UserGroupDto>> CreateUserGroupAsync(UserGroupDto userGroupDto);
        Task<ApiResponse<UserGroupDto>> UpdateUserGroupAsync(UserGroupDto userGroupDto);
        Task<ApiResponse<bool>> DeleteUserGroupAsync(Guid userId, Guid groupId);
    }
}
