using Microsoft.Extensions.Options;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using Serilog;
using System.Security.Claims;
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

        public async Task<ApiResponse<PagedResponse<ClaimRequestResponse>>> GetPendingCompanyClaimsAsync(int? pageNumber, int? pageSize)
        {
            var claimUrl = $"{_urls.UserManagementApi}{UrlsConfig.ClaimOperations.GetPendingCompanyClaimsAsync(pageNumber, pageSize)}";
            Log.Information("Retrieving pending claims for page {pageNumber}, size {pageSize}", pageNumber, pageSize);

            try
            {
                using var claimResponse = await _apiClient.GetAsync(claimUrl).ConfigureAwait(false);
                if (!claimResponse.IsSuccessStatusCode)
                {
                    var responseContent = await claimResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
                    Log.Error("Failed to retrieve claims. Status Code: {statusCode}, Response: {responseContent}",
                        claimResponse.StatusCode, responseContent);
                    return new ApiResponse<PagedResponse<ClaimRequestResponse>>(
                        false,
                        $"Failed to retrieve claims: {claimResponse.StatusCode}",
                        null);
                }

                var claimList = await DeserializeResponseAsync<PagedResponse<ClaimData>>(claimResponse).ConfigureAwait(false);
                if (claimList?.Data == null || !claimList.Data.Any())
                {
                    Log.Information("No pending claims found");
                    return new ApiResponse<PagedResponse<ClaimRequestResponse>>(
                        true,
                        "No pending claims found",
                        new PagedResponse<ClaimRequestResponse>(Array.Empty<ClaimRequestResponse>(), claimList.PageNumber, claimList.PageSize, 0));
                }

                async Task<ClaimRequestResponse> EnrichClaimData(ClaimData item)
                {
                    try
                    {
                        var claimResponse = new ClaimRequestResponse();
                        // Fetch company data
                        var companyUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetCompanyById(item.CompanyId.ToString())}";
                        using var companyResponse = await _apiClient.GetAsync(companyUrl).ConfigureAwait(false);

                        var company = companyResponse.IsSuccessStatusCode
                            ? await DeserializeResponseAsync<ApiResponse<CompanyProfileData>>(companyResponse).ConfigureAwait(false)
                            : null;

                        // Fetch user data
                        var user = await _userCache.GetUserAsync(item.RequestUserId).ConfigureAwait(false);

                        claimResponse.UserInfo = user;
                        claimResponse.CompanyInfo = company?.Data;
                        claimResponse.CreatedOn = item.CreatedOn;
                        claimResponse.Status = item.Status;

                        return claimResponse;
                    }
                    catch (Exception ex)
                    {
                        Log.Warning(ex, "Error enriching claim data for claim");
                        return null; // Return unenriched item instead of failing
                    }
                }

                var enrichedClaims = await Task.WhenAll(claimList.Data.Select(EnrichClaimData)).ConfigureAwait(false);

                Log.Information("Successfully retrieved {count} pending claims", enrichedClaims.Length);
                return new ApiResponse<PagedResponse<ClaimRequestResponse>>(
                    true,
                    "Pending claims retrieved successfully",
                    new PagedResponse<ClaimRequestResponse>(enrichedClaims, claimList.PageNumber, claimList.PageSize, claimList.TotalRecords));
            }
            catch (HttpRequestException ex)
            {
                Log.Error(ex, "HTTP request error while retrieving pending claims");
                return new ApiResponse<PagedResponse<ClaimRequestResponse>>(false, $"Failed to retrieve claims: {ex.Message}", null);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unexpected error while retrieving pending claims");
                return new ApiResponse<PagedResponse<ClaimRequestResponse>>(false, "An unexpected error occurred", null);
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
