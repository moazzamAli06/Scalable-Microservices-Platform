using Microsoft.Extensions.Options;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using Serilog;
using StackExchange.Redis;
using System.Text.Json;
using Web.Promentum.HttpAggregator.Config;
using Web.Promentum.HttpAggregator.Models;

namespace Web.Promentum.HttpAggregator.Services
{
    public class NotificationApiClient : INotificationApiClient
    {
        private readonly HttpClient _apiClient;
        private readonly IRedisUserManager _redisCache;
        private readonly ILogger<NetworkApiClient> _logger;
        private readonly ISubscriptionPlanCacheService _subscriptionPlanCacheService;
        private readonly UrlsConfig _urls;

        public NotificationApiClient(HttpClient apiClient, ILogger<NetworkApiClient> logger, IOptions<UrlsConfig> config, IRedisUserManager redisCache, ISubscriptionPlanCacheService subscriptionPlanCacheService)
        {
            _redisCache = redisCache;
            _apiClient = apiClient;
            _logger = logger;
            _urls = config.Value;
            _subscriptionPlanCacheService = subscriptionPlanCacheService;
        }
        public async Task<ApiResponse<PagedResponse<NotificationData>>> GetNotificationAsync(string userId, int? pageNumber, int? pageSize)
        {
            var notificationUrl = $"{_urls.NotificationApi}{UrlsConfig.NotificationOperations.GetNotification(userId, pageNumber, pageSize)}";

            Log.Information("Get app user notification: {userId}", userId);

            try
            {
                var notificationResponse = await _apiClient.GetAsync(notificationUrl).ConfigureAwait(false);

                // Get subscription plans once
                var subscriptionPlans = await _subscriptionPlanCacheService.GetAllSubscriptionPlansAsync();
                var promentumPlanId = subscriptionPlans.FirstOrDefault(x => x.Name == UserRoles.SuperAdmin)?.Id;
                var advisorPlanId = subscriptionPlans.FirstOrDefault(x => x.Name == UserRoles.Advisor)?.Id;

                if (!notificationResponse.IsSuccessStatusCode)
                {
                    var responseContent = await notificationResponse.Content.ReadAsStringAsync();
                    Log.Error("Failed to retrieve user notifications. Status Code: {statusCode}, Response: {responseContent}",
                              notificationResponse.StatusCode, responseContent);
                    throw new HttpRequestException($"Error retrieving user notifications: {responseContent}");
                }

                var notificationList = await DeserializeResponseAsync<PagedResponse<NotificationData>>(notificationResponse).ConfigureAwait(false);

                var notificationTasks = notificationList.Data.Select(async item =>
                {
                    if (item.Type == NotificationType.InviteToConnect || item.Type == NotificationType.MessageReceived || item.Type == NotificationType.InviteAccepted || item.Type == NotificationType.CompanyJoinRequestRejected ||
                            item.Type == NotificationType.AdvisorAssigned || item.Type == NotificationType.InviteRejected ||
                    item.Type == NotificationType.InviteToConnect || item.Type == NotificationType.InviteAccepted || item.Type == NotificationType.CompanyJoinAccepted || item.Type == NotificationType.CompanyClaimAccepted || item.Type == NotificationType.CompanyJoinRequested)
                    {
                        var user = await _redisCache.GetUserAsync(item.SenderId);
                        item.SenderName = user.Name;
                        item.SenderProfileImageUrl = user.ImageUrl;
                        if (promentumPlanId != null)
                        {
                            var subscription = await _subscriptionPlanCacheService.GetUserSubscriptionAsync(item.SenderId);
                            if (subscription?.PlanId == promentumPlanId || subscription?.PlanId == advisorPlanId)
                            {
                                item.SenderName = UserRoles.SuperAdmin.ToString();
                                item.SenderProfileImageUrl = null;
                            }
                        }
                            
                        item.ProfileImageVisibility = user.ProfileImageVisibility;
                        item.EmailVisibility = user.EmailVisibility;
                        item.PhoneNumberVisibility = user.PhoneNumberVisibility;
                        item.UserInterestVisibility = user.UserInterestVisibility;

                        if (item.ProfileImageVisibility == Visibility.OnlyMe)
                            item.SenderProfileImageUrl = null;

                        if (item.ProfileImageVisibility == Visibility.OnlyConnects && item.Type == NotificationType.InviteToConnect)
                            item.SenderProfileImageUrl = null;


                    }
                    return item;
                });

                var updatedNotifications = await Task.WhenAll(notificationTasks).ConfigureAwait(false);

                // Get subscription plans once
                //var subscriptionPlans = await _subscriptionPlanCacheService.GetAllSubscriptionPlansAsync();
                //var promentumPlanId = subscriptionPlans.FirstOrDefault(x => x.Name == UserRoles.SuperAdmin)?.Id;

                //if (promentumPlanId != null)
                //{
                //    var filteredData = new List<NotificationData>();

                //    foreach (var profile in updatedNotifications)
                //    {
                //        //var user = await _userCache.GetUserAsync(profile.Id);

                //        Log.Information("Going to get user subscription userId:{profile.Id}", profile.Id);
                //        var subscription = await _subscriptionPlanCacheService.GetUserSubscriptionAsync(profile.Id);

                //        if (subscription?.PlanId != promentumPlanId)
                //        {
                //            profile.SenderName = UserRoles.SuperAdmin.ToString();
                //        }
                //        filteredData.Add(profile);
                //    }

                //    updatedNotifications = filteredData.ToArray();
                //}

                Log.Information("User query results retrieved successfully for User ID: {userId}", userId);
                return new ApiResponse<PagedResponse<NotificationData>>(true, "User notifications retrieved successfully",
                    new PagedResponse<NotificationData>(updatedNotifications, notificationList.PageNumber, notificationList.PageSize, notificationList.TotalRecords));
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

        // Helper method to deserialize HTTP response content
        private async Task<T> DeserializeResponseAsync<T>(HttpResponseMessage response)
        {
            response.EnsureSuccessStatusCode();
            var responseData = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(responseData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
