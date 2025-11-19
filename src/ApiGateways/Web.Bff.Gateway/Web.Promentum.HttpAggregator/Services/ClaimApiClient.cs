using Microsoft.Extensions.Options;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using Serilog;
using System.Collections.Concurrent;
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


        public async Task<ApiResponse<PagedResponse<ClaimRequestResponse>>> GetPendingCompanyClaimsAsync(
    int? pageNumber = 1,
    int? pageSize = 50,
    CancellationToken ct = default)
        {
            pageNumber ??= 1;
            pageSize = Math.Clamp(pageSize ?? 50, 1, 200);

            var claimUrl = $"{_urls.UserManagementApi}{UrlsConfig.ClaimOperations.GetPendingCompanyClaimsAsync(pageNumber, pageSize)}";

            Log.Information("Fetching pending claims [Page={Page}, Size={Size}]", pageNumber, pageSize);

            try
            {
                // 1. Get raw claim list (fast)
                using var claimResponse = await _apiClient.GetAsync(claimUrl, ct).ConfigureAwait(false);

                if (!claimResponse.IsSuccessStatusCode)
                {
                    var error = await claimResponse.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                    Log.Error("Failed to fetch claims: {Status} {Error}", claimResponse.StatusCode, error);
                    return new ApiResponse<PagedResponse<ClaimRequestResponse>>(
                        false,
                        $"Failed to retrieve claims: {claimResponse.StatusCode}",
                        null);
                }

                var pagedClaims = await claimResponse.Content
                    .ReadFromJsonAsync<PagedResponse<ClaimData>>(ct)
                    .ConfigureAwait(false);

                if (pagedClaims?.Data == null || !pagedClaims.Data.Any())
                {
                    return new ApiResponse<PagedResponse<ClaimRequestResponse>>(
                        true,
                        "No pending claims found",
                        new PagedResponse<ClaimRequestResponse>(Array.Empty<ClaimRequestResponse>(),pageNumber.Value, pageSize.Value,0));
                }

                var claims = pagedClaims.Data.ToList();

                // 2. Batch fetch ALL companies in ONE call
                var companyIds = claims.Select(c => c.CompanyId).Distinct().ToArray();

                Dictionary<Guid, CompanyProfileData> companiesMap = new();

                if (companyIds.Any())
                {
                    var batchUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetCompanybatch(companyIds)}";

                    using var batchResponse = await _apiClient.GetAsync(batchUrl, ct).ConfigureAwait(false);

                    if (batchResponse.IsSuccessStatusCode)
                    {
                        var batchResult = await batchResponse.Content
                            .ReadFromJsonAsync<Dictionary<string, ApiResponse<CompanyProfileData>>>(ct)
                            .ConfigureAwait(false);

                        if (batchResult != null)
                        {
                            companiesMap = batchResult
                                .Where(kv => kv.Value?.Success == true && kv.Value.Data != null)
                                .ToDictionary(
                                    kv => Guid.Parse(kv.Key),
                                    kv => kv.Value.Data!);
                        }
                    }
                    else
                    {
                        Log.Warning("Company batch endpoint failed, some companies may have null data");
                    }
                }

                // 3. Batch fetch ALL users from Redis cache using your EXISTING GetUserAsync method
                var userIds = claims.Select(c => c.RequestUserId).Distinct().ToArray();

                var usersMap = new ConcurrentDictionary<Guid, UserDto>();

                // Controlled parallelism — 10 at a time max (safe for Redis + DB fallback)
                var parallelism = Math.Min(10, userIds.Length == 0 ? 1 : userIds.Length);

                await Parallel.ForEachAsync(userIds, new ParallelOptions
                {
                    MaxDegreeOfParallelism = parallelism,
                    CancellationToken = ct
                }, async (userId, token) =>
                {
                    try
                    {
                        var user = await _userCache.GetUserAsync(userId).ConfigureAwait(false);
                        if (user != null)
                            usersMap[userId] = user;
                    }
                    catch (Exception ex)
                    {
                        Log.Warning(ex, "Failed to load user {UserId} from cache during batch enrich", userId);
                        // Don't fail the whole request — just skip this user
                    }
                });

                // 4. Enrich in memory — zero extra round trips
                var enriched = claims.Select(claim => new ClaimRequestResponse
                {
                    CreatedOn = claim.CreatedOn,
                    Status = claim.Status,
                    UserInfo = usersMap.TryGetValue(claim.RequestUserId, out var user) ? user : null,
                    CompanyInfo = companiesMap.GetValueOrDefault(claim.CompanyId),
                    // Add any other fields you need
                }).ToList(); // No need to filter — null UserInfo is acceptable

                Log.Information("Successfully enriched {Count} pending claims using batch parallel cache lookup", enriched.Count);


                return new ApiResponse<PagedResponse<ClaimRequestResponse>>(
                    true,
                    "Pending claims retrieved successfully",
                    new PagedResponse<ClaimRequestResponse>(enriched, pagedClaims.PageNumber, pagedClaims.PageSize, pagedClaims.TotalRecords));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Log.Error(ex, "Failed to retrieve pending company claims");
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
