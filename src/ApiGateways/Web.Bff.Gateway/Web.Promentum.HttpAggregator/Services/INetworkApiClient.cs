using Promentum.Shared.utility;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Models.Enum;

namespace Web.Promentum.HttpAggregator.Services
{
    public interface INetworkApiClient
    {
        //Task<ApiResponse<IEnumerable<UserDto>>> GetUnConnectedUsersForDashboardAsync(string userId);
        Task<ApiResponse<PagedResponse<UserProfileData>>> GetNetworkBasedOnQueryAsync(string userId, string? query, int? pageNumber, int? pageSize, SortbyOrder orderType, SearchType searchType);
        Task<ApiResponse<NetworkPagedResponse<ConnectedUser>>> GetConnectedUsersAsync(string userId, string? query, int? pageNumber, int? pageSize);
        Task<ApiResponse<IEnumerable<UserDto>>> GetUnConnectedUsersAsync(string userId, int? pageNumber, int? pageSize);
        Task<ApiResponse<NetworkPagedResponse<ConnectedUser>>> GetAllAssignedUsersAsync(string userId, string? query, int? pageNumber, int? pageSize);
        Task<ApiResponse<IEnumerable<ConnectedUser>>> GetUncontactedAdvisorUsersAsync(string userId);
        Task<ApiResponse<PagedResponse<ConnectedUser>>> GetAssignedUsersBasedOnSubscriptionAsync(Guid userId, string? query, SubscriptionType subscriptionType = SubscriptionType.Premium, int pageNumber = 1, int pageSize = 10);
        Task<ApiResponse<IEnumerable<UserDto>>> GetAdvisorsAsync();
        Task<ApiResponse<object>> AssignAdvisorAsync(string userId, string advisorId);
        Task<ApiResponse<object>> RevokeAdvisorAsync(string userId);
    }
}
