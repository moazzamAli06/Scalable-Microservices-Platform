using Microsoft.Extensions.Configuration;
using Promentum.Shared.Common.Contract;
using StackExchange.Redis;
using System.Text.Json;

namespace Promentum.Shared.utility
{
    public class RedisCacheService: IRedisCache, IRedisUserManager, ISignalrRedisCacheService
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

        public bool IsConnectionExist(string userId)
        {
            var userKey = GetSignalRUserCacheKey(new Guid(userId));

            return _redisConnection.KeyExists(userKey);
        }
        public void AddUserConnection(string userId, string connectionId)
        {
            var userKey = GetSignalRUserCacheKey(new Guid(userId));

            _redisConnection.StringSetAsync(userKey, connectionId, TimeSpan.FromMinutes(int.TryParse(_configuration["JwtSettings:SessionTimeStamp"], out var sessionTimeout) ? sessionTimeout : 60));
        }

        public void RemoveUserConnection(string userId, string connectionId)
        {
            var userKey = GetSignalRUserCacheKey(new Guid(userId));

            _redisConnection.SetRemove(userKey, connectionId);
        }

        public async Task<List<string>> GetUserConnections(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID cannot be null or empty.", nameof(userId));

            if (!Guid.TryParse(userId, out var userGuid))
                throw new ArgumentException("Invalid User ID format.", nameof(userId));

            var userKey = GetSignalRUserCacheKey(userGuid);
            var redisValues = await _redisConnection.SetMembersAsync(userKey);

            // Convert RedisValue[] to List<string>
            return redisValues.Select(value => value.ToString()).ToList();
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

        // Save a list of users to Redis
        public Task SaveAllUsersAsync(IEnumerable<UserDto> users)
        {
            var tasks = users.Select(SaveUserAsync);
            return Task.WhenAll(tasks);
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

        // Helper method to construct Redis key for a user
        private static string GetUserCacheKey(Guid userId) => $"user:{userId}";

        private static string GetSignalRUserCacheKey(Guid userId) => $"signalr:user:{userId}";

        // Helper method to serialize objects
        private static string SerializeObject<T>(T obj) => JsonSerializer.Serialize(obj, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        // Helper method to deserialize objects
        private static T? DeserializeObject<T>(string json) => JsonSerializer.Deserialize<T>(json);
    }

    public class UserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsBusinessPartner { get; set; }
        public string? BusinessCompanyName { get; set; }
        public string? BusinessCompanyPosition { get; set; }
        public Guid? AdvisorId { get; set; }
        public bool IsActive { get; set; }
        public Guid? BusinessCompanyId { get; set; }
        public Guid? HoldingCompanyId { get; set; }
        public DateTimeOffset? CreatedOn { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? Bio { get; set; }
    }
}
