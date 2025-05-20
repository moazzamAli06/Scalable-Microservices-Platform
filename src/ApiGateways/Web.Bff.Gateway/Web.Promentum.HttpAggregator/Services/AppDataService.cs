using Microsoft.Extensions.Options;
using Promentum.Shared.utility;
using System.Text.Json;
using Web.Promentum.HttpAggregator.Config;
using Web.Promentum.HttpAggregator.Models;

namespace Web.Promentum.HttpAggregator.Services
{
    public class AppDataService: IAppDataService
    {
        private readonly HttpClient _apiClient;
        private readonly ILogger<UserManagementApiClient> _logger;
        private readonly UrlsConfig _urls;

        public AppDataService(HttpClient httpClient, ILogger<UserManagementApiClient> logger, IOptions<UrlsConfig> config)
        {
            _apiClient = httpClient;
            _logger = logger;
            _urls = config.Value;
        }

        public async Task<PagedResponse<UserDto>> GetUsersAsync()
        {
            var getUsersUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUsers(1, 1000)}";
            HttpResponseMessage response = await _apiClient.GetAsync(getUsersUrl);
            response.EnsureSuccessStatusCode();

            string content = await response.Content.ReadAsStringAsync();
            return await DeserializeResponseAsync<PagedResponse<UserDto>>(response) ?? new PagedResponse<UserDto>(null, 0, 0, 0);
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
