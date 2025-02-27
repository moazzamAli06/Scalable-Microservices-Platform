using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Response;

namespace Network.Application.Common.Contracts
{
    public interface IAdvisorService
    {
        Task<bool> AssignAdvisorAsync(Guid userId, Guid advisorId);
        Task<bool> RevokeAdvisorAsync(Guid userId);
        Task<NetworkPagedResponse<UserDto>> GetAdvisorAssignedUsersAsync(Guid userId, int pageNumber, int pageSize, string? query);
    }
}
