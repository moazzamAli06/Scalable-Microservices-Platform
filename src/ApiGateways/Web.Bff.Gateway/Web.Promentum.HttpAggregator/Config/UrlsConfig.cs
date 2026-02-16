using Promentum.Shared.utility;
using Web.Promentum.HttpAggregator.Models.Enum;

namespace Web.Promentum.HttpAggregator.Config
{
    public class UrlsConfig
    {
        public class UserManagementOperations
        {
            public static string GetUserProfileById(string userId) => $"/api/user/{userId}";

            public static string GetUserCompanies(string userId, int pageNumber, int pageSize) => $"/api/user/{userId}/company?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetCompanyById(string companyId) => $"/api/company/{companyId}";

            public static string GetCompanybatch(Guid[] companyIds) => $"/api/company/batch?{string.Join("&", companyIds.Select(id => $"ids={id}"))}";
            public static string GetCompanyById(string companyId, string userId) => $"/api/company/{companyId}/userId/{userId}";
			public static string GetUsers(int pageNumber, int pageSize) => $"/api/user?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUsersWithQuery(string? query, int pageNumber, int pageSize) => string.IsNullOrEmpty(query)
                ? $"/api/user?pageNumber={pageNumber}&pageSize={pageSize}"
                : $"/api/user/query/?query={Uri.EscapeDataString(query)}&pageNumber={pageNumber}&pageSize={pageSize}";
            
            public static string GetUsers(string query, int pageNumber, int pageSize) => $"/api/user?query={query}&pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetInterests(int pageNumber, int pageSize) => $"/api/interest?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUserInterestByUserId(string userId) => $"/api/UserInterest/user/{userId}";
            public static string GetIndustries(int pageNumber, int pageSize) => $"/api/Industry?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUserIndustries(string companyId) => $"/api/CompanyIndustry/company/{companyId}/Industry";
            public static string GetCompanyAssociatedUsers(string companyId, int pageNumber, int pageSize) => $"/api/associatedUser/company/{companyId}?pageNumber={pageNumber}&pageSize={pageSize}";
        }

        public class NetworkOperations
        {
            public static string GetUnconnectedUsersAsync(string userId, int? pageNumber, int? pageSize) => $"/api/user/{userId}/unconnected-users?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetConnectedUsers(string userId, string? query, int? pageNumber, int? pageSize) => $"/api/user/{userId}/connectedUsers?query={query}&pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUsersBasedOnQuery(string userId, string? query, int? pageNumber, int? pageSize, SortbyOrder orderType, SearchType searchType) => $"/api/user/{userId}?query={query}&pageNumber={pageNumber}&pageSize={pageSize}&orderType={orderType}&searchType={searchType}";
            public static string GetAllAssignedUsersAsync(string userId, string? query, int? pageNumber, int? pageSize) => $"/api/advisor/{userId}/entrepreneurs?query={query}&pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetAssignedUsersBySubscriptionAsync(Guid userId, string? query, SubscriptionType subscriptionType = SubscriptionType.Premium, int pageNumber = 1, int pageSize = 10) => $"/api/advisor/{userId}/assigned-users?query={query}&subscriptionType={subscriptionType}&pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUncontactedUsersAsync(string userId) => $"/api/advisor/{userId}/uncontacted-entrepreneurs";
            public static string GetAdvisorsList() => $"/api/advisor/list";
            public static string AssignAdvisor(string userId, string advisorId) => $"/api/advisor/{userId}/assign-advisor/{advisorId}";
            public static string RevokeAdvisor(string userId) => $"/api/advisor/{userId}/revoke-advisor";
            public static string GetUserConnectionsById(string userId) => $"/api/connect/{userId}";
            public static string GetUserConnectionStatusById(string currentUserId, string userId) => $"/api/user/currentUserId/{currentUserId}/userId/{userId}";
            public static string GetUserConnectionRequestById(string userId) => $"/api/invitationRequest/user/{userId}";
        }

        public class NotificationOperations
        {
            public static string GetNotification(string userId, int? pageNumber, int? pageSize) => $"/api/notification?userId={userId}&pageNumber={pageNumber}&pageSize={pageSize}";
        }

        public class ClaimOperations
        {
            public static string GetPendingCompanyClaimsAsync(int? pageNumber, int? pageSize) => $"/api/CompanyClaimRequest/pending?pageNumber={pageNumber}&pageSize={pageSize}";
        }

        public string IdentityApi { get; set; }

        public string UserManagementApi { get; set; }

        public string NetworkApi { get; set; }

        public string NotificationApi { get; set; }

        public string SubscriptionApi { get; set; }

        public string ResourceApi { get; set; }
    }
}
