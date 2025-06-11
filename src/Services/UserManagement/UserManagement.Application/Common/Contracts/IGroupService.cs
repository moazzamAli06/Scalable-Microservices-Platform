using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.Group;
using UserManagement.Application.Common.Models.User;

namespace UserManagement.Application.Common.Contracts
{
    public interface IGroupService
    {
        Task<ApiResponse<PagedResponse<GroupDto>>> GetGroupsAsync(int pageNumber, int pageSize);
        Task<ApiResponse<GroupDto>> GetGroupByIdAsync(Guid id);
        Task<ApiResponse<GroupDto>> CreateGroupAsync(GroupDto groupDto);
        Task<ApiResponse<GroupDto>> UpdateGroupAsync(GroupDto groupDto);
        Task<ApiResponse<bool>> DeleteGroupAsync(Guid id);
    }
}
