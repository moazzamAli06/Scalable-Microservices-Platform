using Promentum.Shared.utility;
using Web.Promentum.HttpAggregator.Models.Enum;

namespace Web.Promentum.HttpAggregator.Config
{
    public class UrlsConfig
    {
        public class UserManagementOperations
        {
            public static string GetUserProfileById(string userId) => $"/api/user/{userId}";

            public static string GetUserCompanies(int pageNumber, int pageSize) => $"/api/user/companies?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetCompanyById(string companyId) => $"/api/company/{companyId}";
			public static string GetCompanyById(string companyId, string userId) => $"/api/company/{companyId}/userId/{userId}";
			public static string GetUsers(int pageNumber, int pageSize) => $"/api/user?pageNumber={pageNumber}&pageSize={pageSize}";
            
            public static string GetUsers(string query, int pageNumber, int pageSize) => $"/api/user?query={query}&pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetInterests(int pageNumber, int pageSize) => $"/api/interest?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUserInterest() => $"/api/UserInterest/user/interests";
            public static string GetIndustries(int pageNumber, int pageSize) => $"/api/Industry?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUserIndustries(string companyId) => $"/api/CompanyIndustry/company/{companyId}/Industry";
            public static string GetCompanyAssociatedUsers(string companyId, int pageNumber, int pageSize) => $"/api/associatedUser/company/{companyId}?pageNumber={pageNumber}&pageSize={pageSize}";
        }

        public class NetworkOperations
        {
            public static string GetUnconnectedUsersAsync(int? pageNumber, int? pageSize) => $"/api/user/unconnectedUsers?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetConnectedUsers(string? query, int? pageNumber, int? pageSize) => $"/api/user/connectedUsers?query={query}&pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUsersBasedOnQuery(string? query, int? pageNumber, int? pageSize, SortbyOrder orderType, SearchType searchType) => $"/api/user/search?query={query}&pageNumber={pageNumber}&pageSize={pageSize}&orderType={orderType}&searchType={searchType}";
            public static string GetAllAssignedUsersAsync(string? query, int? pageNumber, int? pageSize) => $"/api/advisor/entrepreneurs?query={query}&pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetAssignedUsersBySubscriptionAsync(string? query, SubscriptionType subscriptionType = SubscriptionType.Premium, int pageNumber = 1, int pageSize = 10) => $"/api/advisor/assigned-users?query={query}&subscriptionType={subscriptionType}&pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUncontactedUsersAsync() => $"/api/advisor/uncontacted-entrepreneurs";
            public static string GetUserConnectionsById() => $"/api/connect/connections";
            public static string GetUserConnectionStatusById(string userId) => $"/api/user/connection-status/{userId}";
            public static string GetUserConnectionRequestById() => $"/api/invitationRequest/user/invitations";
        }

        public class NotificationOperations
        {
            public static string GetNotification(int? pageNumber, int? pageSize) => $"/api/notification?pageNumber={pageNumber}&pageSize={pageSize}";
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
