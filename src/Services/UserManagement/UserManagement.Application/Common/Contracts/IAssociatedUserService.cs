using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.AssociatedUser;

namespace UserManagement.Application.Common.Contracts
{
    public interface IAssociatedUserService
    {
        Task<ApiResponse<bool>> AddAssociatedUserAsync(AssociatedUserDto dto);
        Task<ApiResponse<AssociatedUserDto>> UpdateAssociatedUserAsync(AssociatedUserDto dto);
        Task<PagedResponse<AssociatedUserDto>> GetCompanyUsersAsync(Guid companyId, int pageNumber, int pageSize);
        Task<ApiResponse<bool>> RemoveAssociationAsync(Guid currentUserId, Guid userId, Guid companyId);
        Task<ApiResponse<bool>> SetDefaultPositionAsync(Guid associatedUserId, Guid userId);
    }
}
