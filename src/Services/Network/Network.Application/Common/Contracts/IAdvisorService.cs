using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Response;
using Promentum.Shared.utility;

namespace Network.Application.Common.Contracts
{
    public interface IAdvisorService
    {
        Task<bool> AssignAdvisorAsync(Guid userId, Guid advisorId);
        Task<bool> RevokeAdvisorAsync(Guid userId);
        Task<List<Dtos.UserDto>> GetUncontactedAdvisorUsersAsync(Guid advisorId);
        Task<NetworkPagedResponse<Dtos.UserDto>> GetAdvisorAssignedUsersAsync(Guid userId, int pageNumber, int pageSize, string? query);
        Task<PagedResponse<Application.Common.Dtos.UserDto>> GetAssignedUsersBasedOnSubscriptionAsync(Guid userId, int pageNumber, int pageSize, string? query, SubscriptionType subscriptionType);
        Task<IEnumerable<Application.Common.Dtos.UserDto>> GetAdvisorsAsync();
    }
}
