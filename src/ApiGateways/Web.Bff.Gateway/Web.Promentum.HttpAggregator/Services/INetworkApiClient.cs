using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Models.Enum;

namespace Web.Promentum.HttpAggregator.Services
{
    public interface INetworkApiClient
    {
        Task<ApiResponse<PagedResponse<UserProfileData>>> GetNetworkBasedOnQueryAsync(string userId, string? query, int? pageNumber, int? pageSize, SortbyOrder orderType, SearchType searchType);
        Task<ApiResponse<NetworkPagedResponse<ConnectedUser>>> GetConnectedUsersAsync(string userId, string? query, int? pageNumber, int? pageSize);
        Task<ApiResponse<NetworkPagedResponse<ConnectedUser>>> GetAllAssignedUsersAsync(string userId, string? query, int? pageNumber, int? pageSize);
    }
}
