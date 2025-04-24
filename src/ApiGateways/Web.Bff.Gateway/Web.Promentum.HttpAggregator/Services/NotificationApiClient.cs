using Microsoft.Extensions.Options;
using Promentum.Shared.Common.Contract;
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
        private readonly UrlsConfig _urls;

        public NotificationApiClient(HttpClient apiClient, ILogger<NetworkApiClient> logger, IOptions<UrlsConfig> config, IRedisUserManager redisCache)
        {
            _redisCache = redisCache;
            _apiClient = apiClient;
            _logger = logger;
            _urls = config.Value;
        }
        public async Task<ApiResponse<PagedResponse<NotificationData>>> GetNotificationAsync(string userId, int? pageNumber, int? pageSize)
        {
            var notificationUrl = $"{_urls.NotificationApi}{UrlsConfig.NotificationOperations.GetNotification(userId, pageNumber, pageSize)}";

            Log.Information("Get app user notification: {userId}", userId);

            try
            {
                var notificationResponse = await _apiClient.GetAsync(notificationUrl).ConfigureAwait(false);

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
                    if(item.Type == NotificationType.InviteToConnect || item.Type == NotificationType.MessageReceived || item.Type == NotificationType.InviteAccepted)
                    {
                        var user = await _redisCache.GetUserAsync(item.SenderId);

                        item.SenderName = user.Name;
                        item.SenderProfileImageUrl = user.ImageUrl;
                        item.ProfileImageVisibility = user.ProfileImageVisibility;
                        item.EmailVisibility = user.EmailVisibility;
                        item.PhoneNumberVisibility = user.PhoneNumberVisibility;
                        item.UserInterestVisibility = user.UserInterestVisibility;
                        //var userManagementUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserProfileById(item.SenderId.ToString())}";
                        //Log.Debug("Fetching profile for user ID: {id}", item.Id);

                        //var userManagementResponse = await _apiClient.GetAsync(userManagementUrl).ConfigureAwait(false);

                        //if (!userManagementResponse.IsSuccessStatusCode)
                        //{
                        //    var responseContent = await userManagementResponse.Content.ReadAsStringAsync();
                        //    Log.Error("Failed to retrieve users. Status Code: {statusCode}, Response: {responseContent}",
                        //              userManagementResponse.StatusCode, responseContent);
                        //    throw new HttpRequestException($"Error retrieving users: {responseContent}");
                        //}
                        //else
                        //{
                        //    var userProfileData = await DeserializeResponseAsync<ApiResponse<ConnectedUser>>(userManagementResponse).ConfigureAwait(false);
                        //    item.SenderName = userProfileData.Data.Name;
                        //    item.SenderProfileImageUrl = userProfileData.Data.ImageUrl;
                        //    userManagementResponse.EnsureSuccessStatusCode();
                        //}



                    }
                    return item;
                });

                var updatedNotifications = await Task.WhenAll(notificationTasks).ConfigureAwait(false);

                Log.Information("User query results retrieved successfully for User ID: {userId}", userId);
                return new ApiResponse<PagedResponse<NotificationData>>(true, "User profile retrieved successfully",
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
