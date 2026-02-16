using Promentum.Shared.utility;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Models.Enum;

namespace Web.Promentum.HttpAggregator.Services
{
    public interface IUserManagementApiClient
    {
        Task<ApiResponse<UserProfileCollection>> GetUserProfileAsync(string userId, int pageNumber, int pageSize);
        Task<ApiResponse<UserProfileCollection>> GetUserPublicProfileAsync(string currentUserId, string userId, int pageNumber, int pageSize);
        Task<ApiResponse<UserProfileCollection>> GetSimpleUserProfileInfoAsync(string currentUserId, string userId);
        Task<ApiResponse<PagedResponse<AssociatedUserDto>>> GetCompanyAssociatedUsersAsync(
            string query,
            string currentUserId,
            string companyId,
            int pageNumber,
            int pageSize,
            AssociatedUserType userType,
            SortbyOrder sortBy);

        //Task<ApiResponse<CompanyProfile>> GetCompanyAsync(string companyId, string userId);
		Task<PagedResponse<CompanyProfileData>> GetUserCompaniesAsync(string userId, int pageNumber, int pageSize);
        Task<ApiResponse<PagedResponse<UserDto>>> GetUsersForAdminAsync(string? query, int pageNumber, int pageSize);
    }
}
