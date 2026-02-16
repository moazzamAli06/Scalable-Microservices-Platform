using Amazon.Runtime.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Asn1.Ocsp;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using Serilog;
using System.Text.Json;
using System.Text.Json.Nodes;
using Web.Promentum.HttpAggregator.Config;
using Web.Promentum.HttpAggregator.Models;
using Web.Promentum.HttpAggregator.Models.Enum;

namespace Web.Promentum.HttpAggregator.Services
{
    public class UserManagementApiClient : IUserManagementApiClient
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
        public async Task<ApiResponse<UserProfileCollection>> GetUserProfileAsync(string userId, int pageNumber, int pageSize)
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
                var userCompaniesUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserCompanies(userId, pageNumber, pageSize)}";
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
                var companyList = await DeserializeResponseAsync<PagedResponse<CompanyProfileData>>(userCompaniesTask.Result);
                var userInterestList = await DeserializeResponseAsync<ApiResponse<List<UserInterestDto>>>(userInterestsTask.Result);



                // Populate UserProfileCollection with the retrieved data
                userProfileCollection.UserInfo = userProfile.Data ?? null;
                //userProfileCollection.HoldingCompany = companyList.Data?.SingleOrDefault(x => x.CompanyType == CompanyType.Holding);
                userProfileCollection.BusinessCompanies = new PagedResponse<CompanyProfileData>(companyList.Data?.Where(x => x.CompanyType == CompanyType.Business), companyList.PageNumber, companyList.PageSize, companyList.TotalRecords);
                userProfileCollection.Interests = interestList.Data?.Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
                userProfileCollection.Industries = industryList.Data?.ToList();
                userProfileCollection.UserInterests = userInterestList.Data?.ToList();

                foreach (var businessCompany in userProfileCollection.BusinessCompanies.Data)
                {
                    businessCompany.AssociatedUsers = businessCompany.AssociatedUsers.Where(x => !x.IsDeleted).ToList();
                    foreach (var item in businessCompany.AssociatedUsers)
                    {
                        var user = await _userCache.GetUserAsync(item.UserId);
                        item.Name = user.Name;
                        item.Email = user.Email;
                        // Set ImageUrl only if profile visibility allows
                        item.ImageUrl = item.UserId.ToString() == userId ? user.ImageUrl : ((user.ProfileImageVisibility == Visibility.Anyone ||
                                       (user.ProfileImageVisibility == Visibility.OnlyConnects))
                                       ? user.ImageUrl : null);
                        item.Position = item.Position;
                        item.BusinessCompanyPosition = user.BusinessCompanyPosition;
                        item.BusinessCompanyName = user.BusinessCompanyName;
                        item.BusinessCompanyId = user.BusinessCompanyId;

                    }
                }

                // Populate BusinessCompanyPosition from default position
                if (userProfileCollection.UserInfo != null && userProfileCollection.BusinessCompanies?.Data != null)
                {
                    try
                    {
                        // Find the default AssociatedUser across all companies
                        var defaultAssociatedUser = userProfileCollection.BusinessCompanies.Data
                            .SelectMany(c => c.AssociatedUsers ?? new List<AssociatedUserDto>())
                            .FirstOrDefault(au => au != null && au.UserId == new Guid(userId) && au.IsDefault && !au.IsDeleted);

                        if (defaultAssociatedUser != null && !string.IsNullOrEmpty(defaultAssociatedUser.Position))
                        {
                            var defaultCompany = userProfileCollection.BusinessCompanies.Data
                                .FirstOrDefault(c => c != null && c.Id == defaultAssociatedUser.CompanyId);
                            if (defaultCompany != null)
                            {
                                userProfileCollection.UserInfo.BusinessCompanyPosition = defaultAssociatedUser.Position;
                                userProfileCollection.UserInfo.BusinessCompanyName = defaultCompany.Name;
                                userProfileCollection.UserInfo.BusinessCompanyId = defaultCompany.Id;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Warning(ex, "Error populating default position for User ID: {UserId}", userId);
                        // Continue execution even if default position population fails
                    }
                }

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

                //foreach (var businessCompany in userProfileCollection.BusinessCompanies.Data)
                //{
                //    userProfileCollection.UserInfo.BusinessCompanyId = businessCompany.Id;

                //    foreach (var item in businessCompany.CompanyIndustries)
                //    {
                //        item.Title = industryList.Data.FirstOrDefault(x => x.Id == item.IndustryId).Title;
                //        foreach (var innerItem in item.CompanyServices)
                //        {
                //            innerItem.Title = serviceCollection.FirstOrDefault(x => x.Id == innerItem.ServiceId).Title;
                //        }

                //    }
                //}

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


        public async Task<ApiResponse<UserProfileCollection>> GetUserPublicProfileAsync(string currentUserId, string userId, int pageNumber, int pageSize)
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
                var userCompaniesUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserCompanies(userId, pageNumber, pageSize)}";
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
                var companyList = await DeserializeResponseAsync<PagedResponse<CompanyProfileData>>(userCompaniesTask.Result);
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
                userProfileCollection.BusinessCompanies = new PagedResponse<CompanyProfileData>(companyList.Data?.Where(x => x.CompanyType == CompanyType.Business), companyList.PageNumber, companyList.PageSize, companyList.TotalRecords);
                userProfileCollection.Interests = interestList.Data?.Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
                userProfileCollection.Industries = industryList.Data?.ToList();

                userProfileCollection.UserInfo.Status = userStatus;
                // Log successful retrieval
                Log.Information("User profile retrieved successfully for User ID: {UserId}", userId);

                foreach (var businessCompany in userProfileCollection.BusinessCompanies.Data)
                {
                    //businessCompany.AssociatedUsers = businessCompany.AssociatedUsers.Where(x => !x.IsDeleted && x.UserId != new Guid(currentUserId)).ToList();
                    businessCompany.AssociatedUsers = businessCompany.AssociatedUsers.Where(x => !x.IsDeleted).ToList();
                    foreach (var item in businessCompany.AssociatedUsers)
                    {
                        var user = await _userCache.GetUserAsync(item.UserId);
                        item.Name = user.Name;
                        item.Email = user.Email;
                        // Set ImageUrl only if profile visibility allows
                        item.ImageUrl = (user.ProfileImageVisibility == Visibility.Anyone ||
                                       (user.ProfileImageVisibility == Visibility.OnlyConnects && userStatus == UserStatus.Connected))
                                       ? user.ImageUrl : null;
                        item.Position = item.Position;
                        item.BusinessCompanyPosition = user.BusinessCompanyPosition;
                        item.BusinessCompanyName = user.BusinessCompanyName;
                        item.BusinessCompanyId = user.BusinessCompanyId;
                    }
                }

                // Populate BusinessCompanyPosition from default position for the viewed user
                if (userProfileCollection.UserInfo != null && userProfileCollection.BusinessCompanies?.Data != null)
                {
                    try
                    {
                        // Find the default AssociatedUser across all companies
                        var defaultAssociatedUser = userProfileCollection.BusinessCompanies.Data
                            .SelectMany(c => c.AssociatedUsers ?? new List<AssociatedUserDto>())
                            .FirstOrDefault(au => au != null && au.UserId == new Guid(userId) && au.IsDefault && !au.IsDeleted);

                        if (defaultAssociatedUser != null && !string.IsNullOrEmpty(defaultAssociatedUser.Position))
                        {
                            var defaultCompany = userProfileCollection.BusinessCompanies.Data
                                .FirstOrDefault(c => c != null && c.Id == defaultAssociatedUser.CompanyId);
                            if (defaultCompany != null)
                            {
                                userProfileCollection.UserInfo.BusinessCompanyPosition = defaultAssociatedUser.Position;
                                userProfileCollection.UserInfo.BusinessCompanyName = defaultCompany.Name;
                                userProfileCollection.UserInfo.BusinessCompanyId = defaultCompany.Id;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Warning(ex, "Error populating default position for User ID: {UserId}", userId);
                        // Continue execution even if default position population fails
                    }
                }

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

                foreach (var businessCompany in userProfileCollection.BusinessCompanies.Data)
                {
                    userProfileCollection.UserInfo.BusinessCompanyId = businessCompany.Id;

                    foreach (var item in businessCompany.CompanyIndustries)
                    {
                        item.Title = industryList.Data.FirstOrDefault(x => x.Id == item.IndustryId).Title;
                        //foreach (var innerItem in item.CompanyServices)
                        //{
                        //    innerItem.Title = serviceCollection.FirstOrDefault(x => x.Id == innerItem.ServiceId).Title;
                        //}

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

        public async Task<PagedResponse<CompanyProfileData>> GetUserCompaniesAsync(string userId, int pageNumber, int pageSize)
        {
            // Initialize user profile collection for aggregated response
            var serviceCollection = new List<ServiceDto>();
            // Log start of profile retrieval
            Log.Information("Starting user profile retrieval for User ID: {UserId}", userId);

            try
            {
                // Prepare all URLs
                var industriesUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetIndustries(1, 1000)}";
                var userCompaniesUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUserCompanies(userId, pageNumber, pageSize)}";

                // Send all requests in parallel to optimize response time
                var industryTask = _apiClient.GetAsync(industriesUrl);
                var userCompaniesTask = _apiClient.GetAsync(userCompaniesUrl);

                // Wait for all requests to complete
                await Task.WhenAll(industryTask, userCompaniesTask);

                // Process responses for each task
                var companyList = await DeserializeResponseAsync<PagedResponse<CompanyProfileData>>(userCompaniesTask.Result);

                // Populate UserProfileCollection with the retrieved data
                var industryList = await DeserializeResponseAsync<PagedResponse<IndustryData>>(industryTask.Result);
                var companiesCollection = new PagedResponse<CompanyProfileData>(companyList.Data?.Where(x => x.CompanyType == CompanyType.Business),
                    companyList.PageNumber, companyList.PageSize, companyList.TotalRecords);

                foreach (var businessCompany in companiesCollection.Data)
                {
                    businessCompany.AssociatedUsers = businessCompany.AssociatedUsers.Where(x => !x.IsDeleted).ToList();
                    foreach (var item in businessCompany.AssociatedUsers)
                    {
                        var user = await _userCache.GetUserAsync(item.UserId);
                        item.Name = user.Name;
                        item.Email = user.Email;
                        // Set ImageUrl only if profile visibility allows
                        item.ImageUrl = item.UserId.ToString() == userId ? user.ImageUrl : ((user.ProfileImageVisibility == Visibility.Anyone ||
                                       (user.ProfileImageVisibility == Visibility.OnlyConnects))
                                       ? user.ImageUrl : null);
                        item.Position = item.Position;
                        item.BusinessCompanyPosition = user.BusinessCompanyPosition;
                        item.BusinessCompanyName = user.BusinessCompanyName;
                        item.BusinessCompanyId = user.BusinessCompanyId;
                    }
                }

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

                foreach (var businessCompany in companiesCollection.Data)
                {

                    foreach (var item in businessCompany.CompanyIndustries)
                    {
                        item.Title = industryList.Data.FirstOrDefault(x => x.Id == item.IndustryId).Title;
                        //foreach (var innerItem in item.CompanyServices)
                        //{
                        //    innerItem.Title = serviceCollection.FirstOrDefault(x => x.Id == innerItem.ServiceId).Title;
                        //}

                    }
                }


                // Return the successful response
                return new PagedResponse<CompanyProfileData>(companiesCollection.Data, companiesCollection.PageNumber, companiesCollection.PageSize, companiesCollection.TotalRecords);
            }
            catch (Exception ex)
            {
                // Log the exception and return an error response
                Log.Error(ex, "An error occurred while retrieving user profile for User ID: {UserId}", userId);
                return null;
            }
        }

        public async Task<ApiResponse<PagedResponse<UserDto>>> GetUsersForAdminAsync(string? query, int pageNumber, int pageSize)
        {
            var url = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetUsersWithQuery(query, pageNumber, pageSize)}";
            try
            {
                var response = await _apiClient.GetAsync(url).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Log.Error("Failed to get users for admin. Status: {StatusCode}, Response: {Content}", response.StatusCode, content);

                    // "Users not found" from search should return empty list, not error (better UX)
                    if (response.StatusCode == System.Net.HttpStatusCode.BadRequest && TryParseErrorDetail(content, out var parsedDetail) && parsedDetail != null && parsedDetail.Contains("Users not found", StringComparison.OrdinalIgnoreCase))
                        return new ApiResponse<PagedResponse<UserDto>>(true, "Users retrieved successfully", new PagedResponse<UserDto>(Array.Empty<UserDto>(), pageNumber, pageSize, 0));

                    var message = TryParseErrorDetail(content, out var errorMsg) ? (errorMsg ?? content) : content;
                    return new ApiResponse<PagedResponse<UserDto>>(false, message ?? "Failed to retrieve users", null);
                }
                var paged = await DeserializeResponseAsync<PagedResponse<UserDto>>(response).ConfigureAwait(false);
                return new ApiResponse<PagedResponse<UserDto>>(true, "Users retrieved successfully", paged ?? new PagedResponse<UserDto>(Array.Empty<UserDto>(), pageNumber, pageSize, 0));
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error getting users for admin");
                return new ApiResponse<PagedResponse<UserDto>>(false, ex.Message, null);
            }
        }

        private static bool TryParseErrorDetail(string jsonContent, out string? detail)
        {
            detail = null;
            if (string.IsNullOrWhiteSpace(jsonContent)) return false;
            try
            {
                var doc = JsonSerializer.Deserialize<JsonElement>(jsonContent);
                if (doc.TryGetProperty("detail", out var d)) { detail = d.GetString(); return true; }
                if (doc.TryGetProperty("Detail", out var dP)) { detail = dP.GetString(); return true; }
                if (doc.TryGetProperty("message", out var m)) { detail = m.GetString(); return true; }
                if (doc.TryGetProperty("Message", out var mP)) { detail = mP.GetString(); return true; }
                if (doc.TryGetProperty("title", out var t)) { detail = t.GetString(); return true; }
                if (doc.TryGetProperty("Title", out var tP)) { detail = tP.GetString(); return true; }
            }
            catch { /* ignore */ }
            return false;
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
        public async Task<ApiResponse<PagedResponse<AssociatedUserDto>>> GetCompanyAssociatedUsersAsync(
            string query,
            string currentUserId,
            string companyId,
            int pageNumber,
            int pageSize,
            AssociatedUserType userType,
            SortbyOrder sortBy)
        {
            ArgumentNullException.ThrowIfNull(companyId, nameof(companyId));
            if (pageNumber < 1) throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than 0.");
            if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than 0.");

            try
            {
                var userManagementUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetCompanyAssociatedUsers(companyId, pageNumber, pageSize)}";
                var companyUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetCompanyById(companyId)}";

                var companyResponse = await _apiClient.GetAsync(companyUrl).ConfigureAwait(false);
                var response = await _apiClient.GetAsync(userManagementUrl).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();

                var company = await DeserializeResponseAsync<ApiResponse<CompanyProfileData>>(companyResponse).ConfigureAwait(false);
                var associatedUsers = await DeserializeResponseAsync<PagedResponse<AssociatedUserDto>>(response).ConfigureAwait(false);

                if (associatedUsers == null || associatedUsers.Data == null)
                {
                    _logger.LogWarning("Deserialization returned null for companyId: {CompanyId}", companyId);
                    return new ApiResponse<PagedResponse<AssociatedUserDto>>(false, "Failed to retrieve company users: Invalid response.", null);
                }

                // Fetch all user details in parallel (instead of sequentially)
                var userTasks = associatedUsers.Data.Where(x => !x.IsDeleted)
                    .Select(async item =>
                    {
                        var user = await _userCache.GetUserAsync(item.UserId).ConfigureAwait(false);
                        item.Name = user?.Name ?? string.Empty;
                        item.Email = user?.Email ?? string.Empty;
                        item.ImageUrl = item.UserId.ToString() == currentUserId ? user.ImageUrl : ((user.ProfileImageVisibility == Visibility.Anyone ||
                                       (user.ProfileImageVisibility == Visibility.OnlyConnects))
                                       ? user.ImageUrl : null);
                        item.Position = item?.Position ?? string.Empty;
                        item.BusinessCompanyPosition = user.BusinessCompanyPosition;
                        item.BusinessCompanyName = user.BusinessCompanyName;
                        item.BusinessCompanyId = user.BusinessCompanyId;
                        return item;
                    });
                var enrichedUsers = await Task.WhenAll(userTasks).ConfigureAwait(false);

                // Build query pipeline (filters, sorting, pagination)
                IEnumerable<AssociatedUserDto> filtered = enrichedUsers;

                if (!string.IsNullOrWhiteSpace(query))
                {
                    var searchTerm = query.Trim().ToLower();
                    filtered = filtered.Where(x =>
                        (!string.IsNullOrEmpty(x.Name) && x.Name.ToLower().Contains(searchTerm)) ||
                        (!string.IsNullOrEmpty(x.Email) && x.Email.ToLower().Contains(searchTerm)));
                }

                if (userType != AssociatedUserType.All)
                {
                    filtered = filtered.Where(x => x.AssociatedUserType == userType);
                }

                // Apply sorting
                filtered = sortBy switch
                {
                    SortbyOrder.AlphabeticAsc => filtered.OrderBy(c => c.Name),
                    SortbyOrder.AlphabeticDesc => filtered.OrderByDescending(c => c.Name),
                    SortbyOrder.RecentlyAdded => filtered.OrderByDescending(c => c.CreatedOn),
                    _ => filtered
                };

                // Count after filtering
                var totalRecords = filtered.Count();

                // Apply pagination
                var paginated = filtered
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return new ApiResponse<PagedResponse<AssociatedUserDto>>(
                    success: true,
                    message: "Company associated users retrieved successfully.",
                    data: new PagedResponse<AssociatedUserDto>(
                        data: paginated,
                        pageNumber: pageNumber,
                        pageSize: pageSize,
                        totalRecords: totalRecords
                    )
                );
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to retrieve company users for companyId: {CompanyId}", companyId);
                return new ApiResponse<PagedResponse<AssociatedUserDto>>(false, "Error communicating with user management API.", null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while retrieving company users for companyId: {CompanyId}", companyId);
                return new ApiResponse<PagedResponse<AssociatedUserDto>>(false, "Unexpected error while retrieving company users.", null);
            }
        }

		//public async Task<ApiResponse<CompanyProfile>> GetCompanyAsync(string companyId, string userId)
		//{
		//	// Initialize user profile collection for aggregated response
		//	var companyProfile = new CompanyProfile();
		//	var serviceCollection = new List<ServiceDto>();
		//	// Log start of profile retrieval
		//	Log.Information("Starting retrieval company for Company ID: {companyId}", companyId);

		//	try
		//	{
		//		// Prepare all URLs
		//		var companyUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetCompanyById(companyId)}";
		//		var industriesUrl = $"{_urls.UserManagementApi}{UrlsConfig.UserManagementOperations.GetIndustries(1, 1000)}";

		//		// Send all requests in parallel to optimize response time
		//		var userCompanyTask = _apiClient.GetAsync(companyUrl);
		//		var industryTask = _apiClient.GetAsync(industriesUrl);

		//		// Wait for all requests to complete
		//		await Task.WhenAll(userCompanyTask, industryTask);

		//		// Process responses for each task
		//		var industryList = await DeserializeResponseAsync<PagedResponse<IndustryData>>(industryTask.Result);

		//		// Populate UserProfileCollection with the retrieved data
		//		var company = await DeserializeResponseAsync<ApiResponse<CompanyProfileData>>(userCompanyTask.Result).ConfigureAwait(false);

		//		company.Data.AssociatedUsers = company.Data.AssociatedUsers.Where(x => !x.IsDeleted).ToList();
		//		foreach (var item in company.Data.AssociatedUsers)
		//		{
		//			var user = await _userCache.GetUserAsync(item.UserId);
		//			item.Name = user.Name;
		//			item.Email = user.Email;
		//			// Set ImageUrl only if profile visibility allows
		//			item.ImageUrl = item.UserId.ToString() == userId ? user.ImageUrl : ((user.ProfileImageVisibility == Visibility.Anyone ||
		//						   (user.ProfileImageVisibility == Visibility.OnlyConnects))
		//						   ? user.ImageUrl : null);
		//			item.Position = item.Position;
		//		}
		//		// Log successful retrieval
		//		Log.Information("Company profile retrieved successfully for Company ID: {CompanyId}", companyId);

		//		if (industryList != null)
		//		{
		//			foreach (var item in industryList.Data)
		//			{
		//				foreach (var innerItem in item.Services)
		//				{
		//					serviceCollection.Add(new ServiceDto
		//					{
		//						Id = innerItem.Id,
		//						Title = innerItem.Title,
		//						IndustryId = item.Id
		//					});
		//				}
		//			}
		//		}

		//		foreach (var item in company.Data.CompanyIndustries)
		//		{
		//			item.Title = industryList.Data.FirstOrDefault(x => x.Id == item.IndustryId).Title;
		//			foreach (var innerItem in item.CompanyServices)
		//			{
		//				innerItem.Title = serviceCollection.FirstOrDefault(x => x.Id == innerItem.ServiceId).Title;
		//			}

		//		}
  //              companyProfile.CompanyProfileData = company.Data;
  //              companyProfile.Industries = industryList.Data.ToList();

		//		// Return the successful response
		//		return new ApiResponse<CompanyProfile>(true, "Company profile retrieved successfully", companyProfile);
		//	}
		//	catch (Exception ex)
		//	{
		//		// Log the exception and return an error response
		//		Log.Error(ex, "An error occurred while retrieving company profile for Company ID: {CompanyId}", companyId);
		//		return new ApiResponse<CompanyProfile>(false, "An error occurred while retrieving the company profile", null);
		//	}
		//}

		// Helper method to deserialize HTTP response content
		private async Task<T> DeserializeResponseAsync<T>(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Log.Error("HTTP request failed with status {StatusCode}. URL: {RequestUri}, Response: {ErrorContent}", 
                    response.StatusCode, response.RequestMessage?.RequestUri, errorContent);
                response.EnsureSuccessStatusCode();
            }
            var responseData = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(responseData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }


    }
}
