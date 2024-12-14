using System.Text.Json;
using Amazon.Runtime.Credentials.Internal;
using Microsoft.Extensions.Options;
using Serilog;
using Web.Promentum.HttpAggregator.Config;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Models.Enum;

namespace Web.Promentum.HttpAggregator.Services
{
    public class NetworkApiClient: INetworkApiClient
    {
        private readonly HttpClient _apiClient;
        private readonly ILogger<NetworkApiClient> _logger;
        private readonly UrlsConfig _urls;

        public NetworkApiClient(HttpClient apiClient, ILogger<NetworkApiClient> logger, IOptions<UrlsConfig> config)
        {
            _apiClient = apiClient;
            _logger = logger;
            _urls = config.Value;
        }
        
        public async Task<ApiResponse<PagedResponse<UserProfileData>>> GetNetworkBasedOnQueryAsync(string userId, string? query, int? pageNumber, int? pageSize, SortbyOrder orderType, SearchType searchType)
        {
            var networkUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.GetUsersBasedOnQuery(userId, query, pageNumber, pageSize, orderType, searchType)}";

            Log.Information("Get app users based on query: {query}", query);

            try
            {
                var networkResponse = await _apiClient.GetAsync(networkUrl).ConfigureAwait(false);
                var networkList = await DeserializeResponseAsync<PagedResponse<UserProfileData>>(networkResponse).ConfigureAwait(false);

                var userProfileTasks = networkList.Data.Select(async item =>
                {
                    var userManagementUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserProfileById(item.Id.ToString())}";
                    var userManagementResponse = await _apiClient.GetAsync(userManagementUrl).ConfigureAwait(false);
                    var userProfileData = await DeserializeResponseAsync<ApiResponse<UserProfileData>>(userManagementResponse).ConfigureAwait(false);
                    item.CreatedOn = userProfileData.Data.CreatedOn;
                    item.BusinessCompanyName = userProfileData.Data.BusinessCompanyName;
                    item.BusinessCompanyPosition = userProfileData.Data.BusinessCompanyPosition;
                    return item;
                });

                var updatedProfiles = await Task.WhenAll(userProfileTasks).ConfigureAwait(false);

                Log.Information("User query results retrieved successfully for User ID: {User Id}", userId);
                return new ApiResponse<PagedResponse<UserProfileData>>(true, "User  profile retrieved successfully", 
                    new PagedResponse<UserProfileData>(updatedProfiles, networkList.PageNumber, networkList.PageSize, networkList.TotalRecords));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while retrieving user profiles for User ID: {User Id}", userId);
                throw; // Consider throwing a custom exception or returning an error response
            }
        }

        // Helper method to deserialize HTTP response content
        private async Task<T> DeserializeResponseAsync<T>(HttpResponseMessage response)
        {
            response.EnsureSuccessStatusCode();
            var responseData = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(responseData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
