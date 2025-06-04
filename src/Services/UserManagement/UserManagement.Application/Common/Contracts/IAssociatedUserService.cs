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
        Task<IEnumerable<AssociatedUserDto>> GetCompanyUsersAsync(Guid companyId);
    }
}
