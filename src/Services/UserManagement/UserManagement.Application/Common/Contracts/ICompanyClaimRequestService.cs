using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.AssociatedUser;
using UserManagement.Application.Common.Models.CompanyClaimRequest;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICompanyClaimRequestService
    {
        Task<(bool Success, string Message, CompanyClaimRequest? Request)> CreateClaimRequestAsync(Guid companyId, Guid requestUserId);
        Task<CompanyClaimRequest> GetClaimRequestAsync(Guid companyId, Guid requestUserId);
        Task<PagedResponse<CompanyClaimRequest>> GetClaimRequestsAsync(int pageNumber, int pageSize);
        Task<IEnumerable<CompanyClaimRequest>> GetPendingClaimRequestsAsync();
        Task<IEnumerable<CompanyClaimRequest>> GetPendingClaimRequestsAgainstCompanyIdAsync(Guid companyId);
        Task<(bool Success, string Message)> UpdateClaimStatusAsync(Guid companyId, Guid requestUserId, ClaimRequestStatus status);
        Task<bool> DeleteClaimRequestAsync(Guid companyId, Guid requestUserId);
    }
}
