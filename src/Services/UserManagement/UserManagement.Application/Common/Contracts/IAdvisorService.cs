using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Common.Contracts
{
    public interface IAdvisorService
    {
        Task<bool> AssignAdvisorAsync(Guid userId, Guid advisorId);
        Task<bool> RevokeAdvisorAsync(Guid userId);
    }
}
