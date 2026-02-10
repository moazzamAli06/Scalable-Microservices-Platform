using System.Text.Json;
using Amazon.Runtime.Credentials.Internal;
using MailKit.Search;
using Microsoft.Extensions.Options;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Settings;
using Promentum.Shared.utility;
using Serilog;
using StackExchange.Redis;
using Web.Promentum.HttpAggregator.Config;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Models.Enum;
using static System.Net.WebRequestMethods;

namespace Web.Promentum.HttpAggregator.Services
{
    public class NetworkApiClient : INetworkApiClient
    {
        private readonly HttpClient _apiClient;
        private readonly ISignalrRedisCacheService _signalRCache;
        private readonly IRedisUserManager _userCache;
        private readonly ISubscriptionPlanCacheService _subscriptionPlanCacheService;
        private readonly ILogger<NetworkApiClient> _logger;
        private readonly UrlsConfig _urls;

        public NetworkApiClient(HttpClient apiClient, ILogger<NetworkApiClient> logger, IOptions<UrlsConfig> config, ISignalrRedisCacheService signalRCache,
            IRedisUserManager userCache,
            ISubscriptionPlanCacheService subscriptionPlanCacheService)
        {
            _signalRCache = signalRCache;
            _userCache = userCache;
            _apiClient = apiClient;
            _logger = logger;
            _urls = config.Value;
            _subscriptionPlanCacheService = subscriptionPlanCacheService;
        }

        public async Task<ApiResponse<NetworkPagedResponse<ConnectedUser>>> GetConnectedUsersAsync(string userId, string? query, int? pageNumber, int? pageSize)
        {
            var networkUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.GetConnectedUsers(userId, query, pageNumber, pageSize)}";

            Log.Information("Get app users based on query: {query}", query);

            try
            {
                var networkResponse = await _apiClient.GetAsync(networkUrl).ConfigureAwait(false);

                if (!networkResponse.IsSuccessStatusCode)
                {
                    var responseContent = await networkResponse.Content.ReadAsStringAsync();
                    Log.Error("Failed to retrieve users. Status Code: {statusCode}, Response: {responseContent}",
                              networkResponse.StatusCode, responseContent);
                    throw new HttpRequestException($"Error retrieving users: {responseContent}");
                }

                var networkList = await DeserializeResponseAsync<NetworkPagedResponse<ConnectedUser>>(networkResponse).ConfigureAwait(false);

                var userProfileTasks = networkList.Data.Select(async item =>
                {
                    var status = _signalRCache.IsConnectionExist(item.Id.ToString()) ? OnlineStatus.Online : OnlineStatus.Away;
                    var user = await _userCache.GetUserAsync(item.Id);
                    item.Name = user.Name;
                    item.Email = user.Email;
                    item.IsActive = user.IsActive;
                    item.ImageUrl = user.ImageUrl;
                    item.Status = status;
                    item.ProfileImageVisibility = user.ProfileImageVisibility;
                    item.EmailVisibility = user.EmailVisibility;
                    item.PhoneNumberVisibility = user.PhoneNumberVisibility;
                    item.UserInterestVisibility = user.UserInterestVisibility;
                    item.BusinessCompanyPosition = user.BusinessCompanyPosition;
                    item.BusinessCompanyName = user.BusinessCompanyName;
                    item.BusinessCompanyId = user.BusinessCompanyId;

                    if (item.ProfileImageVisibility == Visibility.OnlyMe)
                        item.ImageUrl = null;

                    if (item.EmailVisibility == Visibility.OnlyMe)
                        item.Email = null;

                    if (item.PhoneNumberVisibility == Visibility.OnlyMe)
                        item.PhoneNumber = null;

                    return item;
                });

                var updatedProfiles = await Task.WhenAll(userProfileTasks).ConfigureAwait(false);

                Log.Information("User connected network retrieved successfully for User ID: {userId}", userId);
                return new ApiResponse<NetworkPagedResponse<ConnectedUser>>(true, "User connected network retrieved successfully",
                    new NetworkPagedResponse<ConnectedUser>(updatedProfiles.Where(x => x.IsActive == true), networkList.PageNumber, networkList.PageSize, networkList.TotalRecords, networkList.UnreadCount));
            }
            catch (HttpRequestException httpEx)
            {
                Log.Error(httpEx, "HTTP request error while retrieving user profiles for User ID: {userId}", userId);
                throw; // Optionally return a friendly error response
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while retrieving user profiles for User ID: {userId}", userId);
                throw; // Consider throwing a custom exception or returning an error response
            }
        }

        public async Task<ApiResponse<IEnumerable<UserDto>>> GetUnConnectedUsersAsync(string userId, int? pageNumber, int? pageSize)
        {
            var networkUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.GetUnconnectedUsersAsync(userId, pageNumber, pageSize)}";

            Log.Information($"Get unconnected users list for userId {userId}");

            try
            {
                var networkResponse = await _apiClient.GetAsync(networkUrl).ConfigureAwait(false);

                if (!networkResponse.IsSuccessStatusCode)
                {
                    var responseContent = await networkResponse.Content.ReadAsStringAsync();
                    Log.Error("Failed to retrieve users. Status Code: {statusCode}, Response: {responseContent}",
                              networkResponse.StatusCode, responseContent);
                    throw new HttpRequestException($"Error retrieving users: {responseContent}");
                }

                var networkList = await DeserializeResponseAsync<IEnumerable<UserDto>>(networkResponse).ConfigureAwait(false);

                Log.Information("Deserialized network list with {count} users", networkList.Count());

                var userProfileTasks = networkList.Select(async item =>
                {
                    var user = await _userCache.GetUserAsync(item.Id);
                    item.Name = user.Name;
                    item.Email = user.Email;
                    item.IsActive = user.IsActive;
                    item.ImageUrl = user.ImageUrl;
                    item.Bio = user.Bio;
                    item.ProfileImageVisibility = user.ProfileImageVisibility;
                    item.EmailVisibility = user.EmailVisibility;
                    item.PhoneNumberVisibility = user.PhoneNumberVisibility;
                    item.UserInterestVisibility = user.UserInterestVisibility;
                    item.BusinessCompanyPosition = user.BusinessCompanyPosition;
                    item.BusinessCompanyName = user.BusinessCompanyName;
                    item.BusinessCompanyId = user.BusinessCompanyId;

                    if (item.ProfileImageVisibility == Visibility.OnlyMe || item.ProfileImageVisibility == Visibility.OnlyConnects)
                        item.ImageUrl = null;

                    if (item.EmailVisibility == Visibility.OnlyMe || item.EmailVisibility == Visibility.OnlyConnects)
                        item.Email = null;

                    if (item.PhoneNumberVisibility == Visibility.OnlyMe || item.PhoneNumberVisibility == Visibility.OnlyConnects)
                        item.PhoneNumber = null;

                    return item;
                });

                var updatedProfiles = await Task.WhenAll(userProfileTasks).ConfigureAwait(false);

                Log.Information("Enriching user profiles with subscription data. user count {count}", updatedProfiles.Count());

                // Get subscription plans once
                var subscriptionPlans = await _subscriptionPlanCacheService.GetAllSubscriptionPlansAsync();
                var promentumPlanId = subscriptionPlans.FirstOrDefault(x => x.Name == UserRoles.SuperAdmin)?.Id;

                if (promentumPlanId != null)
                {
                    var filteredProfiles = new List<UserDto>();

                    foreach (var profile in updatedProfiles)
                    {
                        //var user = await _userCache.GetUserAsync(profile.Id);

                        Log.Information("Going to get user subscription userId:{profile.Id}", profile.Id);
                        var subscription = await _subscriptionPlanCacheService.GetUserSubscriptionAsync(profile.Id);

                        if (subscription?.PlanId != promentumPlanId)
                        {
                            filteredProfiles.Add(profile);
                        }
                    }

                    updatedProfiles = filteredProfiles.ToArray();
                }

                

                Log.Information("User unconnected network retrieved successfully for User ID: {userId}", userId);
                return new ApiResponse<IEnumerable<UserDto>>(true, "User unconnected network retrieved successfully", updatedProfiles.Where(x => x.IsActive == true));
            }
            catch (HttpRequestException httpEx)
            {
                Log.Error(httpEx, "HTTP request error while retrieving user profiles for User ID: {userId}", userId);
                throw; // Optionally return a friendly error response
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while retrieving user profiles for User ID: {userId}", userId);
                throw; // Consider throwing a custom exception or returning an error response
            }
        }

        public async Task<ApiResponse<PagedResponse<UserProfileData>>> GetNetworkBasedOnQueryAsync(string userId, string? query, int? pageNumber, int? pageSize, SortbyOrder orderType, SearchType searchType)
        {
            var networkUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.GetUsersBasedOnQuery(userId, query, pageNumber, pageSize, orderType, searchType)}";

            Log.Information("Get app users based on query: {query}", query);

            try
            {
                var networkResponse = await _apiClient.GetAsync(networkUrl).ConfigureAwait(false);

                if (networkResponse.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    Log.Warning("Received null response from endpoint for query: {query}", query);
                    return new ApiResponse<PagedResponse<UserProfileData>>(
                        false,
                        "No response received from the server",
                        new PagedResponse<UserProfileData> (new List<UserProfileData>(), 1, 10 , 0 ));
                }

                if (!networkResponse.IsSuccessStatusCode)
                {
                    var responseContent = await networkResponse.Content.ReadAsStringAsync();
                    Log.Error("Failed to retrieve users. Status Code: {statusCode}, Response: {responseContent}",
                              networkResponse.StatusCode, responseContent);
                    throw new HttpRequestException($"Error retrieving users: {responseContent}");
                }
                //networkResponse.EnsureSuccessStatusCode(); // Ensures HTTP status 200-299
                var networkList = await DeserializeResponseAsync<PagedResponse<UserProfileData>>(networkResponse).ConfigureAwait(false);

                

                var userProfileTasks = networkList.Data.Select(async item =>
                {
                    var user = await _userCache.GetUserAsync(item.Id);
                    item.Status = searchType == SearchType.community ? (UserStatus)item.Status : UserStatus.Connected;
                    item.Name = user.Name;
                    item.Email = user.Email;
                    item.IsActive = user.IsActive;
                    item.ImageUrl = user.ImageUrl;
                    item.ProfileImageVisibility = user.ProfileImageVisibility;
                    item.EmailVisibility = user.EmailVisibility;
                    item.PhoneNumberVisibility = user.PhoneNumberVisibility;
                    item.UserInterestVisibility = user.UserInterestVisibility;
                    item.BusinessCompanyPosition = user.BusinessCompanyPosition;
                    item.BusinessCompanyName = user.BusinessCompanyName;
                    item.BusinessCompanyId = user.BusinessCompanyId;

                    if (searchType == SearchType.community)
                    {
                        if (item.ProfileImageVisibility == Visibility.OnlyMe || item.ProfileImageVisibility == Visibility.OnlyConnects)
                            item.ImageUrl = null;

                        if (item.EmailVisibility == Visibility.OnlyMe || item.EmailVisibility == Visibility.OnlyConnects)
                            item.Email = null;

                        if (item.PhoneNumberVisibility == Visibility.OnlyMe || item.PhoneNumberVisibility == Visibility.OnlyConnects)
                            item.PhoneNumber = null;
                    }
                    else if(searchType == SearchType.connections)
                    {
                        if (item.ProfileImageVisibility == Visibility.OnlyMe)
                            item.ImageUrl = null;

                        if (item.EmailVisibility == Visibility.OnlyMe)
                            item.Email = null;

                        if (item.PhoneNumberVisibility == Visibility.OnlyMe)
                            item.PhoneNumber = null;
                    }

                    return item;
                });

               
                var updatedProfiles = await Task.WhenAll(userProfileTasks).ConfigureAwait(false);

                // Get subscription plans once
                //var subscriptionPlans = await _subscriptionPlanCacheService.GetAllSubscriptionPlansAsync();
                //var promentumPlanId = subscriptionPlans.FirstOrDefault(x => x.Name == UserRoles.SuperAdmin)?.Id;

                //if (promentumPlanId != null)
                //{
                //    var filteredProfiles = new List<UserProfileData>();

                //    foreach (var profile in updatedProfiles)
                //    {
                //        //var user = await _userCache.GetUserAsync(profile.Id);

                //        Log.Information("Going to get user subscription userId:{profile.Id}", profile.Id);
                //        var subscription = await _subscriptionPlanCacheService.GetUserSubscriptionAsync(profile.Id);

                //        if (subscription?.PlanId != promentumPlanId)
                //        {
                //            filteredProfiles.Add(profile);
                //        }
                //    }

                //    updatedProfiles = filteredProfiles.ToArray();
                //}

                Log.Information("User query results retrieved successfully for User ID: {userId}", userId);
                return new ApiResponse<PagedResponse<UserProfileData>>(true, "User profile retrieved successfully",
                    new PagedResponse<UserProfileData>(updatedProfiles.Where(x => x.IsActive == true), networkList.PageNumber, networkList.PageSize, networkList.TotalRecords));
            }
            catch (HttpRequestException httpEx)
            {
                Log.Error(httpEx, "HTTP request error while retrieving user profiles for User ID: {userId}", userId);
                throw; // Optionally return a friendly error response
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while retrieving user profiles for User ID: {userId}", userId);
                throw; // Consider throwing a custom exception or returning an error response
            }
        }


        public async Task<ApiResponse<NetworkPagedResponse<ConnectedUser>>> GetAllAssignedUsersAsync(string userId, string? query, int? pageNumber, int? pageSize)
        {
            var networkUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.GetAllAssignedUsersAsync(userId, query, pageNumber, pageSize)}";

            Log.Information("Get app users based on query: {query}", query);

            try
            {

                var networkResponse = await _apiClient.GetAsync(networkUrl).ConfigureAwait(false);

                if (!networkResponse.IsSuccessStatusCode)
                {
                    var responseContent = await networkResponse.Content.ReadAsStringAsync();
                    Log.Error("Failed to retrieve users. Status Code: {statusCode}, Response: {responseContent}",
                              networkResponse.StatusCode, responseContent);
                    throw new HttpRequestException($"Error retrieving users: {responseContent}");
                }

                var networkList = await DeserializeResponseAsync<NetworkPagedResponse<ConnectedUser>>(networkResponse).ConfigureAwait(false);

                var userProfileTasks = networkList.Data.Select(async item =>
                {
                    var status = _signalRCache.IsConnectionExist(item.Id.ToString()) ? OnlineStatus.Online : OnlineStatus.Away;
                    var user = await _userCache.GetUserAsync(item.Id);
                    item.Name = user.Name;
                    item.Email = user.Email;
                    item.IsActive = user.IsActive;
                    item.ImageUrl = user.ImageUrl;
                    item.Status = status;
                    item.ProfileImageVisibility = user.ProfileImageVisibility;
                    item.EmailVisibility = user.EmailVisibility;
                    item.PhoneNumberVisibility = user.PhoneNumberVisibility;
                    item.UserInterestVisibility = user.UserInterestVisibility;
                    item.BusinessCompanyPosition = user.BusinessCompanyPosition;
                    item.BusinessCompanyName = user.BusinessCompanyName;
                    item.BusinessCompanyId = user.BusinessCompanyId;

                    if (item.ProfileImageVisibility == Visibility.OnlyMe)
                        item.ImageUrl = null;

                    if (item.EmailVisibility == Visibility.OnlyMe)
                        item.Email = null;

                    if (item.PhoneNumberVisibility == Visibility.OnlyMe)
                        item.PhoneNumber = null;

                    return item;
                });

                var updatedProfiles = await Task.WhenAll(userProfileTasks).ConfigureAwait(false);

                foreach (var item in updatedProfiles)
                {

                    item.SubscriptionType = await _subscriptionPlanCacheService.GetSubscription(item.Id);
                }

                Log.Information("User query results retrieved successfully for User ID: {userId}", userId);
                return new ApiResponse<NetworkPagedResponse<ConnectedUser>>(true, "User connected network retrieved successfully",
                    new NetworkPagedResponse<ConnectedUser>(updatedProfiles.Where(x => x.IsActive == true), networkList.PageNumber, networkList.PageSize, networkList.TotalRecords, networkList.UnreadCount));
            }
            catch (HttpRequestException httpEx)
            {
                Log.Error(httpEx, "HTTP request error while retrieving user profiles for User ID: {userId}", userId);
                throw; // Optionally return a friendly error response
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while retrieving user profiles for User ID: {userId}", userId);
                throw; // Consider throwing a custom exception or returning an error response
            }
        }

        public async Task<ApiResponse<IEnumerable<ConnectedUser>>> GetUncontactedAdvisorUsersAsync(string userId)
        {
            var requestUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.GetUncontactedUsersAsync(userId)}";

            var networkResponse = await _apiClient.GetAsync(requestUrl).ConfigureAwait(false);

            if (!networkResponse.IsSuccessStatusCode)
            {
                var responseContent = await networkResponse.Content.ReadAsStringAsync();
                Log.Error("Failed to retrieve users. Status Code: {statusCode}, Response: {responseContent}",
                          networkResponse.StatusCode, responseContent);
                throw new HttpRequestException($"Error retrieving users: {responseContent}");
            }

            var networkList = await DeserializeResponseAsync<IEnumerable<ConnectedUser>>(networkResponse).ConfigureAwait(false);

            var userProfileTasks = networkList.Select(async item =>
            {
                var user = await _userCache.GetUserAsync(item.Id);
                item.Name = user.Name;
                item.Email = user.Email;
                item.IsActive = user.IsActive;
                item.ImageUrl = user.ImageUrl;
                item.ProfileImageVisibility = user.ProfileImageVisibility;
                item.EmailVisibility = user.EmailVisibility;
                item.PhoneNumberVisibility = user.PhoneNumberVisibility;
                item.UserInterestVisibility = user.UserInterestVisibility;
                item.BusinessCompanyPosition = user.BusinessCompanyPosition;
                item.BusinessCompanyName = user.BusinessCompanyName;
                item.BusinessCompanyId = user.BusinessCompanyId;

                if (item.ProfileImageVisibility == Visibility.OnlyMe || item.ProfileImageVisibility == Visibility.OnlyConnects)
                    item.ImageUrl = null;

                if (item.EmailVisibility == Visibility.OnlyMe || item.EmailVisibility == Visibility.OnlyConnects)
                    item.Email = null;

                if (item.PhoneNumberVisibility == Visibility.OnlyMe || item.PhoneNumberVisibility == Visibility.OnlyConnects)
                    item.PhoneNumber = null;

                return item;
            });

            var updatedProfiles = await Task.WhenAll(userProfileTasks).ConfigureAwait(false);

            foreach (var item in updatedProfiles)
            {

                item.SubscriptionType = await _subscriptionPlanCacheService.GetSubscription(item.Id);
            }

            Log.Information("User query results retrieved successfully for User ID: {userId}", userId);
            return new ApiResponse<IEnumerable<ConnectedUser>>(true, "User profile retrieved successfully", updatedProfiles.Where(x => x.IsActive == true).ToList());
        }

        public async Task<ApiResponse<PagedResponse<ConnectedUser>>> GetAssignedUsersBasedOnSubscriptionAsync(Guid userId, string? query, SubscriptionType subscriptionType = SubscriptionType.Premium, int pageNumber = 1, int pageSize = 10)
        {
            var requestUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.GetAssignedUsersBySubscriptionAsync(userId, query, subscriptionType, pageNumber, pageSize)}";

            var networkResponse = await _apiClient.GetAsync(requestUrl).ConfigureAwait(false);

            if (!networkResponse.IsSuccessStatusCode)
            {
                var responseContent = await networkResponse.Content.ReadAsStringAsync();
                Log.Error("Failed to retrieve users. Status Code: {statusCode}, Response: {responseContent}",
                          networkResponse.StatusCode, responseContent);
                throw new HttpRequestException($"Error retrieving users: {responseContent}");
            }

            var networkList = await DeserializeResponseAsync<PagedResponse<ConnectedUser>>(networkResponse).ConfigureAwait(false);

            var userProfileTasks = networkList.Data.Select(async item =>
            {
                var user = await _userCache.GetUserAsync(item.Id);
                item.Name = user.Name;
                item.Email = user.Email;
                item.IsActive = user.IsActive;
                item.ImageUrl = user.ImageUrl;
                item.ProfileImageVisibility = user.ProfileImageVisibility;
                item.EmailVisibility = user.EmailVisibility;
                item.PhoneNumberVisibility = user.PhoneNumberVisibility;
                item.UserInterestVisibility = user.UserInterestVisibility;
                item.BusinessCompanyPosition = user.BusinessCompanyPosition;
                item.BusinessCompanyName = user.BusinessCompanyName;
                item.BusinessCompanyId = user.BusinessCompanyId;

                if (item.ProfileImageVisibility == Visibility.OnlyMe)
                    item.ImageUrl = null;

                if (item.EmailVisibility == Visibility.OnlyMe)
                    item.Email = null;

                if (item.PhoneNumberVisibility == Visibility.OnlyMe)
                    item.PhoneNumber = null;

                return item;
            });

            var updatedProfiles = await Task.WhenAll(userProfileTasks).ConfigureAwait(false);

            foreach (var item in updatedProfiles)
            {

                item.SubscriptionType = await _subscriptionPlanCacheService.GetSubscription(item.Id);
            }

            Log.Information("User query results retrieved successfully for User ID: {userId}", userId);
            return new ApiResponse<PagedResponse<ConnectedUser>>(true, "Advisor assigned user based on subscription retrieved.",
                    new PagedResponse<ConnectedUser>(updatedProfiles.Where(x => x.IsActive == true), networkList.PageNumber, networkList.PageSize, networkList.TotalRecords));
        }

        public async Task<ApiResponse<IEnumerable<UserDto>>> GetAdvisorsAsync()
        {
            var requestUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.GetAdvisorsList()}";
            var response = await _apiClient.GetAsync(requestUrl).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                Log.Error("Failed to get advisors. Status: {StatusCode}, Response: {Content}", response.StatusCode, content);
                throw new HttpRequestException($"Error retrieving advisors: {content}");
            }
            var advisors = await DeserializeResponseAsync<IEnumerable<UserDto>>(response).ConfigureAwait(false);
            return new ApiResponse<IEnumerable<UserDto>>(true, "Advisors retrieved successfully", advisors ?? Array.Empty<UserDto>());
        }

        public async Task<ApiResponse<object>> AssignAdvisorAsync(string userId, string advisorId)
        {
            var requestUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.AssignAdvisor(userId, advisorId)}";
            var response = await _apiClient.PostAsync(requestUrl, null).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                Log.Error("Failed to assign advisor. Status: {StatusCode}, Response: {Content}", response.StatusCode, content);
                var message = TryGetErrorMessage(content);
                return new ApiResponse<object>(false, message, null);
            }
            return new ApiResponse<object>(true, "Advisor assigned successfully.", null);
        }

        public async Task<ApiResponse<object>> RevokeAdvisorAsync(string userId)
        {
            var requestUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.RevokeAdvisor(userId)}";
            var response = await _apiClient.PostAsync(requestUrl, null).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                Log.Error("Failed to revoke advisor. Status: {StatusCode}, Response: {Content}", response.StatusCode, content);
                var message = TryGetErrorMessage(content);
                return new ApiResponse<object>(false, message, null);
            }
            return new ApiResponse<object>(true, "Advisor revoked successfully.", null);
        }

        // Helper method to deserialize HTTP response content
        private async Task<T> DeserializeResponseAsync<T>(HttpResponseMessage response)
        {
            response.EnsureSuccessStatusCode();
            var responseData = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(responseData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        private static string TryGetErrorMessage(string jsonContent)
        {
            if (string.IsNullOrWhiteSpace(jsonContent)) return "An error occurred.";
            try
            {
                var doc = JsonSerializer.Deserialize<JsonElement>(jsonContent);
                if (doc.TryGetProperty("message", out var msg)) return msg.GetString() ?? jsonContent;
                if (doc.TryGetProperty("Message", out var msgPascal)) return msgPascal.GetString() ?? jsonContent;
            }
            catch { /* fall through to return raw */ }
            return jsonContent;
        }

    }
}
