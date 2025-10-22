using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.AssociatedUser;
using UserManagement.Application.Common.Models.Join;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICompanyJoinRequestService
    {
        Task<(bool Success, string Message, CompanyJoinRequest? Request)> CreateJoinRequestAsync(Guid companyId, Guid requestUserId);
        Task<CompanyJoinRequest> GetJoinRequestAsync(Guid companyId, Guid requestUserId);
        Task<PagedResponse<CompanyJoinRequest>> GetJoinRequestsAsync(int pageNumber, int pageSize);
        Task<IEnumerable<CompanyJoinRequest>> GetPendingJoinRequestsAsync();
        Task<IEnumerable<CompanyJoinRequest>> GetPendingJoinRequestsAgainstCompanyIdAsync(Guid companyId);
        Task<(bool Success, string Message)> UpdateJoinStatusAsync(Guid companyId, Guid requestUserId, JoinRequestStatus status);
        Task<bool> DeleteJoinRequestAsync(Guid companyId, Guid requestUserId);
    }
}
