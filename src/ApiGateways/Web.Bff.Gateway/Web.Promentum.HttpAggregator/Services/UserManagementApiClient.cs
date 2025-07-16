using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using Serilog;
using System.Text.Json;
using Web.Promentum.HttpAggregator.Config;
using Web.Promentum.HttpAggregator.Models;

namespace Web.Promentum.HttpAggregator.Services
{
    public class UserManagementApiClient: IUserManagementApiClient
    {
        private readonly HttpClient _apiClient;
        private readonly ILogger<UserManagementApiClient> _logger;
        private readonly IRedisUserManager _userCache;
        private readonly UrlsConfig _urls;

        public UserManagementApiClient(HttpClient httpClient, ILogger<UserManagementApiClient> logger,
            IRedisUserManager userCache,
            IOptions<UrlsConfig> config)
        {
            _apiClient = httpClient;
            _userCache = userCache;
            _logger = logger;
            _urls = config.Value;
        }
        public async Task<ApiResponse<UserProfileCollection>> GetUserProfileAsync(string userId)
        {
            // Initialize user profile collection for aggregated response
            var userProfileCollection = new UserProfileCollection();
            var serviceCollection = new List<ServiceDto>();
            // Log start of profile retrieval
            Log.Information("Starting user profile retrieval for User ID: {UserId}", userId);

            try
            {
                // Prepare all URLs
                var interestsUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetInterests(1, 1000)}";
                var industriesUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetIndustries(1, 1000)}";
                var userProfileUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserProfileById(userId)}";
                var userCompaniesUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserCompanies(userId)}";
                var userInterestsUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserInterestByUserId(userId)}";

                // Send all requests in parallel to optimize response time
                var interestTask = _apiClient.GetAsync(interestsUrl);
                var industryTask = _apiClient.GetAsync(industriesUrl);
                var userProfileTask = _apiClient.GetAsync(userProfileUrl);
                var userCompaniesTask = _apiClient.GetAsync(userCompaniesUrl);
                var userInterestsTask = _apiClient.GetAsync(userInterestsUrl);

                // Wait for all requests to complete
                await Task.WhenAll(interestTask, industryTask, userProfileTask, userCompaniesTask, userInterestsTask);

                // Process responses for each task
                var interestList = await DeserializeResponseAsync<PagedResponse<InterestData>>(interestTask.Result);
                var industryList = await DeserializeResponseAsync<PagedResponse<IndustryData>>(industryTask.Result);
                var userProfile = await DeserializeResponseAsync<ApiResponse<UserProfileData>>(userProfileTask.Result);
                var companyList = await DeserializeResponseAsync<ApiResponse<List<CompanyProfileData>>>(userCompaniesTask.Result);
                var userInterestList = await DeserializeResponseAsync<ApiResponse<List<UserInterestDto>>>(userInterestsTask.Result);

                

                // Populate UserProfileCollection with the retrieved data
                userProfileCollection.UserInfo = userProfile.Data ?? null;
                userProfileCollection.HoldingCompany = companyList.Data?.SingleOrDefault(x => x.CompanyType == CompanyType.Holding);
                userProfileCollection.BusinessCompanies = companyList.Data?.Where(x => x.CompanyType == CompanyType.Business).ToList();
                userProfileCollection.Interests = interestList.Data?.Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
                userProfileCollection.Industries = industryList.Data?.ToList();
                userProfileCollection.UserInterests = userInterestList.Data?.ToList();

                foreach(var businessCompany in userProfileCollection.BusinessCompanies)
                {

                    foreach (var item in businessCompany.AssociatedUsers)
                    {
                        var user = await _userCache.GetUserAsync(item.UserId);
                        item.Name = user.Name;
                        item.Email = user.Email;
                        item.ImageUrl = user.ImageUrl;
                        item.Position = user.BusinessCompanyPosition;
                    }
                }

                // Log successful retrieval
                Log.Information("User profile retrieved successfully for User ID: {UserId}", userId);

                if(industryList != null)
                {
                    foreach (var item in industryList.Data)
                    {
                        foreach(var innerItem in item.Services)
                        {
                            serviceCollection.Add(new ServiceDto
                            {
                                Id = innerItem.Id,
                                Title = innerItem.Title,
                                IndustryId = item.Id
                            });
                        }
                    }
                }

                foreach(var businessCompany in userProfileCollection.BusinessCompanies)
                {
                    userProfileCollection.UserInfo.BusinessCompanyId = businessCompany.Id;

                    foreach (var item in businessCompany.CompanyIndustries)
                    {
                        item.Title = industryList.Data.FirstOrDefault(x => x.Id == item.IndustryId).Title;
                        foreach (var innerItem in item.CompanyServices)
                        {
                            innerItem.Title = serviceCollection.FirstOrDefault(x => x.Id == innerItem.ServiceId).Title;
                        }

                    }
                }

                if(userProfileCollection.HoldingCompany != null)
                {
                    userProfileCollection.UserInfo.HoldingCompanyId = userProfileCollection.HoldingCompany.Id;
                    
                    foreach (var item in userProfileCollection.HoldingCompany.CompanyIndustries)
                    {
                        item.Title = industryList.Data.FirstOrDefault(x => x.Id == item.IndustryId).Title;
                        foreach (var innerItem in item.CompanyServices)
                        {
                            innerItem.Title = serviceCollection.FirstOrDefault(x => x.Id == innerItem.ServiceId).Title;
                        }

                    }
                }

                // Return the successful response
                return new ApiResponse<UserProfileCollection>(true, "User profile retrieved successfully", userProfileCollection);
            }
            catch (Exception ex)
            {
                // Log the exception and return an error response
                Log.Error(ex, "An error occurred while retrieving user profile for User ID: {UserId}", userId);
                return new ApiResponse<UserProfileCollection>(false, "An error occurred while retrieving the user profile", null);
            }
        }


        public async Task<ApiResponse<UserProfileCollection>> GetUserPublicProfileAsync(string currentUserId, string userId)
        {
            // Initialize user profile collection for aggregated response
            var userProfileCollection = new UserProfileCollection();
            var serviceCollection = new List<ServiceDto>();
            // Log start of profile retrieval
            Log.Information("Starting user profile retrieval for User ID: {UserId}", userId);

            try
            {
                // Prepare all URLs
                var interestsUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetInterests(1, 1000)}";
                var industriesUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetIndustries(1, 1000)}";
                var userProfileUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserProfileById(userId)}";
                var userCompaniesUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserCompanies(userId)}";
                var userInterestsUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserInterestByUserId(userId)}";
                var userStatusUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.GetUserConnectionStatusById(currentUserId, userId)}";
                // Send all requests in parallel to optimize response time
                var interestTask = _apiClient.GetAsync(interestsUrl);
                var industryTask = _apiClient.GetAsync(industriesUrl);
                var userProfileTask = _apiClient.GetAsync(userProfileUrl);
                var userCompaniesTask = _apiClient.GetAsync(userCompaniesUrl);
                var userInterestsTask = _apiClient.GetAsync(userInterestsUrl);
                var userStatusTask = _apiClient.GetAsync(userStatusUrl);
                // Wait for all requests to complete
                await Task.WhenAll(interestTask, industryTask, userProfileTask, userCompaniesTask, userInterestsTask);

                // Process responses for each task
                var interestList = await DeserializeResponseAsync<PagedResponse<InterestData>>(interestTask.Result);
                var industryList = await DeserializeResponseAsync<PagedResponse<IndustryData>>(industryTask.Result);
                var userProfile = await DeserializeResponseAsync<ApiResponse<UserProfileData>>(userProfileTask.Result);
                var companyList = await DeserializeResponseAsync<ApiResponse<List<CompanyProfileData>>>(userCompaniesTask.Result);
                var userInterestList = await DeserializeResponseAsync<ApiResponse<List<UserInterestDto>>>(userInterestsTask.Result);
                var userStatus = await DeserializeResponseAsync<UserStatus>(userStatusTask.Result);

                // Populate UserProfileCollection with the retrieved data
                userProfileCollection.UserInfo = userProfile.Data ?? null;
                userProfileCollection.UserInterests = userInterestList.Data?.ToList();

                if (userProfileCollection.UserInfo.ProfileImageVisibility == Visibility.OnlyMe)
                    userProfileCollection.UserInfo.ImageUrl = null;
                else if (userProfileCollection.UserInfo.ProfileImageVisibility == Visibility.OnlyConnects && userStatus != UserStatus.Connected)
                    userProfileCollection.UserInfo.ImageUrl = null;

                if (userProfileCollection.UserInfo.EmailVisibility == Visibility.OnlyMe)
                    userProfileCollection.UserInfo.Email = null;
                else if (userProfileCollection.UserInfo.EmailVisibility == Visibility.OnlyConnects && userStatus != UserStatus.Connected)
                    userProfileCollection.UserInfo.Email = null;

                if (userProfileCollection.UserInfo.PhoneNumberVisibility == Visibility.OnlyMe)
                    userProfileCollection.UserInfo.PhoneNumber = null;
                else if (userProfileCollection.UserInfo.PhoneNumberVisibility == Visibility.OnlyConnects && userStatus != UserStatus.Connected)
                    userProfileCollection.UserInfo.PhoneNumber = null;

                if (userProfileCollection.UserInfo.UserInterestVisibility == Visibility.OnlyMe)
                    userProfileCollection.UserInterests = null;
                else if (userProfileCollection.UserInfo.UserInterestVisibility == Visibility.OnlyConnects && userStatus != UserStatus.Connected)
                    userProfileCollection.UserInterests = null;

                userProfileCollection.HoldingCompany = companyList.Data?.SingleOrDefault(x => x.CompanyType == CompanyType.Holding);
                userProfileCollection.BusinessCompanies = companyList.Data?.Where(x => x.CompanyType == CompanyType.Business).ToList();
                userProfileCollection.Interests = interestList.Data?.Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
                userProfileCollection.Industries = industryList.Data?.ToList();
                
                userProfileCollection.UserInfo.Status = userStatus;
                // Log successful retrieval
                Log.Information("User profile retrieved successfully for User ID: {UserId}", userId);

                if (industryList != null)
                {
                    foreach (var item in industryList.Data)
                    {
                        foreach (var innerItem in item.Services)
                        {
                            serviceCollection.Add(new ServiceDto
                            {
                                Id = innerItem.Id,
                                Title = innerItem.Title,
                                IndustryId = item.Id
                            });
                        }
                    }
                }

                foreach (var businessCompany in userProfileCollection.BusinessCompanies)
                {
                    userProfileCollection.UserInfo.BusinessCompanyId = businessCompany.Id;

                    foreach (var item in businessCompany.CompanyIndustries)
                    {
                        item.Title = industryList.Data.FirstOrDefault(x => x.Id == item.IndustryId).Title;
                        foreach (var innerItem in item.CompanyServices)
                        {
                            innerItem.Title = serviceCollection.FirstOrDefault(x => x.Id == innerItem.ServiceId).Title;
                        }

                    }
                }


                if (userProfileCollection.HoldingCompany != null)
                {
                    userProfileCollection.UserInfo.HoldingCompanyId = userProfileCollection.HoldingCompany.Id;

                    foreach (var item in userProfileCollection.HoldingCompany.CompanyIndustries)
                    {
                        item.Title = industryList.Data.FirstOrDefault(x => x.Id == item.IndustryId).Title;
                        foreach (var innerItem in item.CompanyServices)
                        {
                            innerItem.Title = serviceCollection.FirstOrDefault(x => x.Id == innerItem.ServiceId).Title;
                        }

                    }
                }

                // Return the successful response
                return new ApiResponse<UserProfileCollection>(true, "User profile retrieved successfully", userProfileCollection);
            }
            catch (Exception ex)
            {
                // Log the exception and return an error response
                Log.Error(ex, "An error occurred while retrieving user profile for User ID: {UserId}", userId);
                return new ApiResponse<UserProfileCollection>(false, "An error occurred while retrieving the user profile", null);
            }
        }

        public async Task<ApiResponse<UserProfileCollection>> GetSimpleUserProfileInfoAsync(string currentUserId, string userId)
        {
            // Initialize user profile collection for aggregated response
            var userProfileCollection = new UserProfileCollection();
            var serviceCollection = new List<ServiceDto>();
            // Log start of profile retrieval
            Log.Information("Starting user profile retrieval for User ID: {UserId}", userId);

            try
            {
                // Prepare all URLs
                
                var userProfileUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserProfileById(userId)}";
                var userStatusUrl = $"{_urls.NetworkApi}{UrlsConfig.NetworkOperations.GetUserConnectionStatusById(currentUserId, userId)}";
                // Send all requests in parallel to optimize response time
                var userProfileTask = _apiClient.GetAsync(userProfileUrl);
                var userStatusTask = _apiClient.GetAsync(userStatusUrl);
                // Wait for all requests to complete
                await Task.WhenAll(userProfileTask, userStatusTask);

                // Process responses for each task
                var userProfile = await DeserializeResponseAsync<ApiResponse<UserProfileData>>(userProfileTask.Result);
                var userStatus = await DeserializeResponseAsync<UserStatus>(userStatusTask.Result);

                // Populate UserProfileCollection with the retrieved data
                userProfileCollection.UserInfo = userProfile.Data ?? null;
                if (userProfileCollection.UserInfo.ProfileImageVisibility == Visibility.OnlyMe)
                    userProfileCollection.UserInfo.ImageUrl = null;
                else if (userProfileCollection.UserInfo.ProfileImageVisibility == Visibility.OnlyConnects && userStatus != UserStatus.Connected)
                    userProfileCollection.UserInfo.ImageUrl = null;

                if (userProfileCollection.UserInfo.EmailVisibility == Visibility.OnlyMe)
                    userProfileCollection.UserInfo.Email = null;
                else if (userProfileCollection.UserInfo.EmailVisibility == Visibility.OnlyConnects && userStatus != UserStatus.Connected)
                    userProfileCollection.UserInfo.Email = null;

                if (userProfileCollection.UserInfo.PhoneNumberVisibility == Visibility.OnlyMe)
                    userProfileCollection.UserInfo.PhoneNumber = null;
                else if (userProfileCollection.UserInfo.PhoneNumberVisibility == Visibility.OnlyConnects && userStatus != UserStatus.Connected)
                    userProfileCollection.UserInfo.PhoneNumber = null;

                if (userProfileCollection.UserInfo.UserInterestVisibility == Visibility.OnlyMe)
                    userProfileCollection.UserInterests = null;
                else if (userProfileCollection.UserInfo.UserInterestVisibility == Visibility.OnlyConnects && userStatus != UserStatus.Connected)
                    userProfileCollection.UserInterests = null;


                userProfileCollection.UserInfo.Status = userStatus;
                // Log successful retrieval
                Log.Information("User profile retrieved successfully for User ID: {UserId}", userId);

                // Return the successful response
                return new ApiResponse<UserProfileCollection>(true, "User profile retrieved successfully", userProfileCollection);
            }
            catch (Exception ex)
            {
                // Log the exception and return an error response
                Log.Error(ex, "An error occurred while retrieving user profile for User ID: {UserId}", userId);
                return new ApiResponse<UserProfileCollection>(false, "An error occurred while retrieving the user profile", null);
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
