using Microsoft.Extensions.Configuration;
using Promentum.Shared.Common.Contract;
using StackExchange.Redis;
using System.Text.Json;

namespace Promentum.Shared.utility
{
    public class RedisCacheService: IRedisCache, IRedisUserManager, ISignalrRedisCacheService, ISubscriptionPlanCacheService
    {
        private readonly IDatabase _redisConnection;
        private readonly IConfiguration _configuration;
        public RedisCacheService(IConnectionMultiplexer redisConnection, IConfiguration configuration)
        {
            _redisConnection = redisConnection.GetDatabase();
            _configuration = configuration;
        }

        // Check if a key exists in Redis
        public Task<bool> KeyExistsAsync(RedisKey key) => _redisConnection.KeyExistsAsync(key);

        // Set a string value for a given key
        public Task<bool> StringSetAsync(RedisKey key, RedisValue value) => _redisConnection.StringSetAsync(key, value, TimeSpan.FromMinutes(int.TryParse(_configuration["JwtSettings:SessionTimeStamp"], out var sessionTimeout) ? sessionTimeout : 60));

        // Get a string value by key
        public Task<RedisValue> StringGetAsync(RedisKey key) => _redisConnection.StringGetAsync(key);

        // Delete a key from Redis
        public Task<bool> KeyDeleteAsync(RedisKey key) => _redisConnection.KeyDeleteAsync(key);

        //////////////////////////////////////////////////////////////////////////////////////////////////////
        // SignalR User Management
        public bool IsConnectionExist(string userId) => _redisConnection.KeyExists(GetSignalRUserCacheKey(new Guid(userId)));

        public async Task AddUserConnectionAsync(string userId, string connectionId)
        {
            var key = GetSignalRUserCacheKey(new Guid(userId));
            // Store connection IDs as a Redis Set so multiple connections per user are supported
            await _redisConnection.SetAddAsync(key, connectionId);

            // Refresh TTL based on session timeout
            var sessionTimeout = int.TryParse(_configuration["JwtSettings:SessionTimeStamp"], out var timeout) ? timeout : 60;
            await _redisConnection.KeyExpireAsync(key, TimeSpan.FromMinutes(sessionTimeout));
        }

        // Remove all connections for a user (used when explicitly clearing presence)
        public Task<bool> RemoveUserConnectionAsync(string userId) =>
            _redisConnection.KeyDeleteAsync(GetSignalRUserCacheKey(new Guid(userId)));

        // Remove a specific SignalR connection for a user
        public async Task RemoveUserConnection(string userId, string connectionId)
        {
            var key = GetSignalRUserCacheKey(new Guid(userId));

            await _redisConnection.SetRemoveAsync(key, connectionId);

            // If no connections remain, delete the key
            var remainingConnections = await _redisConnection.SetLengthAsync(key);
            if (remainingConnections == 0)
            {
                await _redisConnection.KeyDeleteAsync(key);
            }
        }

        public async Task<List<string>> GetUserConnectionsAsync(string userId)
        {
            var redisValues = await _redisConnection.SetMembersAsync(GetSignalRUserCacheKey(new Guid(userId)));
            return redisValues.Select(value => value.ToString()).ToList();
        }
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //////////////////////////////////////////////////////////////////////////////////////////////////////
        // Subscription Plan Management
        public async Task<IEnumerable<SubscriptionPlanDto>> GetAllSubscriptionPlansAsync()
        {
            var data = await _redisConnection.StringGetAsync(GetSubscriptionPlanCacheKey());
            return data.HasValue ? DeserializeObject<IEnumerable<SubscriptionPlanDto>>(data) ?? [] : [];
        }

        public Task SaveAllSubscriptionPlansAsync(IEnumerable<SubscriptionPlanDto> subscriptionPlans)
        {
            var data = SerializeObject(subscriptionPlans);
            return _redisConnection.StringSetAsync(GetSubscriptionPlanCacheKey(), data);
        }

        public async Task<SubscriptionPlanDto?> GetSubscriptionPlanAsync(Guid planId)
        {
            var data = await _redisConnection.StringGetAsync(GetSubscriptionPlanKey(planId));
            return data.HasValue ? DeserializeObject<SubscriptionPlanDto>(data) : null;
        }

        public Task SaveSubscriptionPlanAsync(SubscriptionPlanDto subscriptionPlan)
        {
            var data = SerializeObject(subscriptionPlan);
            return _redisConnection.StringSetAsync(GetSubscriptionPlanKey(subscriptionPlan.Id), data);
        }

        public Task<bool> DeleteSubscriptionPlanAsync(Guid planId) => _redisConnection.KeyDeleteAsync(GetSubscriptionPlanKey(planId));
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //////////////////////////////////////////////////////////////////////////////////////////////////////
        // User Subscription Management
        public async Task<List<UserSubscriptionDto>> GetAllUserSubscriptionsAsync()
        {
            var server = _redisConnection.Multiplexer.GetServer(_redisConnection.Multiplexer.GetEndPoints().First());

            var userSubscriptions = new List<UserSubscriptionDto>();

            await foreach (var key in server.KeysAsync(pattern: "userSubscription:*"))
            {
                var subscriptionData = await _redisConnection.StringGetAsync(key);
                if (subscriptionData.HasValue)
                {
                    var subscription = DeserializeObject<UserSubscriptionDto>(subscriptionData);
                    if (subscription != null)
                    {
                        userSubscriptions.Add(subscription);
                    }
                }
            }

            return userSubscriptions;
        }

        public Task SaveAllUserSubscriptionAsync(IEnumerable<UserSubscriptionDto> userSubscription)
        {
            var tasks = userSubscription.Select(SaveUserSubscriptionAsync);
            return Task.WhenAll(tasks);
        }
        public Task SaveUserSubscriptionAsync(UserSubscriptionDto userSubscription)
        {
            var data = SerializeObject(userSubscription);
            return _redisConnection.StringSetAsync(GetUserSubscriptionCacheKey(userSubscription.UserId), data);
        }

        public async Task<UserSubscriptionDto?> GetUserSubscriptionAsync(Guid userId)
        {
            var data = await _redisConnection.StringGetAsync(GetUserSubscriptionCacheKey(userId));
            return data.HasValue ? DeserializeObject<UserSubscriptionDto>(data) : null;
        }

        public Task<bool> DeleteUserSubscriptionAsync(Guid userId) => _redisConnection.KeyDeleteAsync(GetUserSubscriptionCacheKey(userId));


        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // User Management
        public Task SaveAllUsersAsync(IEnumerable<UserDto> users)
        {
            var tasks = users.Select(SaveUserAsync);
            return Task.WhenAll(tasks);
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var server = _redisConnection.Multiplexer.GetServer(_redisConnection.Multiplexer.GetEndPoints().First());

            var users = new List<UserDto>();

            await foreach (var key in server.KeysAsync(pattern: "user:*"))
            {
                var userData = await _redisConnection.StringGetAsync(key);
                if (userData.HasValue)
                {
                    var user = DeserializeObject<UserDto>(userData);
                    if (user != null)
                    {
                        users.Add(user);
                    }
                }
            }
            return users;
        }

        // Save a single user to Redis
        public Task SaveUserAsync(UserDto user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            var userKey = GetUserCacheKey(user.Id);
            var userData = SerializeObject(user);

            return _redisConnection.StringSetAsync(userKey, userData);
        }

        // Get a specific user by userId
        public async Task<UserDto?> GetUserAsync(Guid userId)
        {
            var userKey = GetUserCacheKey(userId);
            var userData = await _redisConnection.StringGetAsync(userKey);

            return userData.HasValue ? DeserializeObject<UserDto>(userData) : null;
        }

        // Update an existing user in Redis
        public async Task UpdateUserAsync(UserDto user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            var userKey = GetUserCacheKey(user.Id);
            var userExists = await _redisConnection.KeyExistsAsync(userKey);

            if (!userExists)
            {
                throw new KeyNotFoundException($"User with ID {user.Id} not found in cache.");
            }

            await SaveUserAsync(user);
        }

        // Delete a user from Redis
        public Task DeleteUserAsync(Guid userId)
        {
            var userKey = GetUserCacheKey(userId);
            return _redisConnection.KeyDeleteAsync(userKey);
        }
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        // Helper method to construct Redis key for a user
        private static string GetUserCacheKey(Guid userId) => $"user:{userId}";

        private static string GetSubscriptionPlanCacheKey() => "subscriptionPlans";
        private static string GetSubscriptionPlanKey(Guid planId) => $"subscriptionPlan:{planId}";
        private static string GetUserSubscriptionCacheKey(Guid userId) => $"userSubscription:{userId}";

        private static string GetSignalRUserCacheKey(Guid userId) => $"signalr:user:{userId}";

        // Helper method to serialize objects
        private static string SerializeObject<T>(T obj) => JsonSerializer.Serialize(obj, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        // Helper method to deserialize objects
        private static T? DeserializeObject<T>(string json) => JsonSerializer.Deserialize<T>(json);



        public async Task<SubscriptionType> GetSubscription(Guid userId)
        {
            var userSubscriptionPlan = await GetUserSubscriptionAsync(userId);
            if (userSubscriptionPlan is null)
            {
                return SubscriptionType.Freemium;
            }

            var subscriptionPlans = await GetAllSubscriptionPlansAsync();
            var subscriptionPlan = subscriptionPlans.SingleOrDefault(x => x.Id == userSubscriptionPlan.PlanId);

            if (subscriptionPlan is not null && PremiumPlans.Contains(subscriptionPlan.Name))
            {
                return SubscriptionType.Premium;
            }

            return SubscriptionType.Freemium;
        }

        private static readonly HashSet<string> PremiumPlans = new(StringComparer.OrdinalIgnoreCase)
        {
            "Entrepreneur-Essential",
            "Entrepreneur-Advanced",
            "Entrepreneur-Extensive"
        };
    }

    public class UserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsBusinessPartner { get; set; }
        public Guid? AdvisorId { get; set; }
        public SubscriptionType SubscriptionType { get; set; }
        public Visibility ProfileImageVisibility { get; set; } = Visibility.Anyone;
        public Visibility EmailVisibility { get; set; } = Visibility.Anyone;
        public Visibility PhoneNumberVisibility { get; set; } = Visibility.Anyone;
        public Visibility UserInterestVisibility { get; set; } = Visibility.Anyone;
        public bool IsActive { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? Bio { get; set; }
        public string? BusinessCompanyPosition { get; set; }
        public string? BusinessCompanyName { get; set; }
        public Guid? BusinessCompanyId { get; set; }
    }

    public class SubscriptionPlanDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int DurationInDays { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } = false;
    }

    public class UserSubscriptionDto
    {
        public Guid UserId { get; set; }
        public Guid PlanId { get; set; }
    }
    public enum SubscriptionType
    {
        Freemium,
        Premium
    }
    public enum Visibility
    {
        OnlyMe,
        OnlyConnects,
        Anyone
    }
}
