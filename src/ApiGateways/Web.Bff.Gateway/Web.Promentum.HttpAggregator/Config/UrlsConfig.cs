namespace Web.Promentum.HttpAggregator.Config
{
    public class UrlsConfig
    {
        public class UserManagementOperations
        {
            public static string GetUserProfileById(string userId) => $"/api/user/{userId}";

            public static string GetUserCompanies(string userId) => $"/api/user/{userId}/company";
            public static string GetCompanyById(string companyId) => $"/api/company/{companyId}";

            public static string GetInterests(int pageNumber, int pageSize) => $"/api/interest?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUserInterestByUserId(string userId) => $"/api/UserInterest/user/{userId}";
            public static string GetIndustries(int pageNumber, int pageSize) => $"/api/Industry?pageNumber={pageNumber}&pageSize={pageSize}";
            public static string GetUserIndustries(string companyId) => $"/api/CompanyIndustry/company/{companyId}/Industry";
        }

        public class BasketOperations
        {
            public static string GetItemById(string id) => $"/api/v1/basket/{id}";

            public static string UpdateBasket() => "/api/v1/basket";
        }

        public class OrdersOperations
        {
            public static string GetOrderDraft() => "/api/v1/orders/draft";
        }

        public string IdentityApi { get; set; }

        public string UserManagementApi { get; set; }

        public string NetworkApi { get; set; }

        public string NotificationApi { get; set; }

        public string SubscriptionApi { get; set; }

        public string ResourceApi { get; set; }
    }
}
