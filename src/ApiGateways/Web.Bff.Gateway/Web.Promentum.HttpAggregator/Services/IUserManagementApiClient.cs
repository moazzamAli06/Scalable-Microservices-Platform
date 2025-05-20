using Promentum.Shared.utility;
using Web.Promentum.HttpAggregator.Models;

namespace Web.Promentum.HttpAggregator.Services
{
    public interface IUserManagementApiClient
    {
        Task<ApiResponse<UserProfileCollection>> GetUserProfileAsync(string userId);
        Task<ApiResponse<UserProfileCollection>> GetUserPublicProfileAsync(string currentUserId, string userId);
        Task<ApiResponse<UserProfileCollection>> GetSimpleUserProfileInfoAsync(string currentUserId, string userId);
    }
}
