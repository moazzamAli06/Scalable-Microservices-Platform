using Microsoft.Extensions.Options;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using Serilog;
using System.Text.Json;
using Web.Promentum.HttpAggregator.Config;
using Web.Promentum.HttpAggregator.Models;
using static System.Net.WebRequestMethods;

namespace Web.Promentum.HttpAggregator.Services
{
    public class ClaimApiClient: IClaimApiClient
    {
        private readonly HttpClient _apiClient;
        private readonly IRedisUserManager _userCache;
        private readonly ILogger<ClaimApiClient> _logger;
        private readonly UrlsConfig _urls;

        public ClaimApiClient(HttpClient apiClient, ILogger<ClaimApiClient> logger, IOptions<UrlsConfig> config,
            IRedisUserManager userCache)
        {
            _userCache = userCache;
            _apiClient = apiClient;
            _logger = logger;
            _urls = config.Value;
        }

        public async Task<ApiResponse<PagedResponse<ClaimData>>> GetPendingCompanyClaimsAsync(int? pageNumber, int? pageSize)
        {
            var claimUrl = $"{_urls.UserManagementApi}{UrlsConfig.ClaimOperations.GetPendingCompanyClaimsAsync(pageNumber, pageSize)}";

            Log.Information("Get pending claims");

            try
            {
                var claimResponse = await _apiClient.GetAsync(claimUrl).ConfigureAwait(false);

                if (!claimResponse.IsSuccessStatusCode)
                {
                    var responseContent = await claimResponse.Content.ReadAsStringAsync();
                    Log.Error("Failed to retrieve users. Status Code: {statusCode}, Response: {responseContent}",
                              claimResponse.StatusCode, responseContent);
                    throw new HttpRequestException($"Error retrieving users: {responseContent}");
                }

                var claimList = await DeserializeResponseAsync<PagedResponse<ClaimData>>(claimResponse).ConfigureAwait(false);

                var claimTasks = claimList.Data.Select(async item =>
                {
                    var user = await _userCache.GetUserAsync(item.RequestUserId);
                    item.SenderName = user.Name;
                    item.SenderProfileImageUrl = user.ImageUrl;
                    item.ProfileImageVisibility = user.ProfileImageVisibility;
                    item.EmailVisibility = user.EmailVisibility;

                    if (item.ProfileImageVisibility == Visibility.OnlyMe)
                        item.SenderProfileImageUrl = null;

                    return item;
                });

                var claims = await Task.WhenAll(claimTasks).ConfigureAwait(false);

                Log.Information("User requested claims retrieved successfully");
                return new ApiResponse<PagedResponse<ClaimData>>(true, "Pending claims retrieved successfully",
                    new PagedResponse<ClaimData>(claims, claimList.PageNumber, claimList.PageSize, claimList.TotalRecords));
            }
            catch (HttpRequestException httpEx)
            {
                Log.Error(httpEx, "HTTP request error while retrieving pending claims");
                throw; // Optionally return a friendly error response
            }
            catch (Exception ex)
            {
                Log.Error(ex, "HTTP request error while retrieving pending claims");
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
