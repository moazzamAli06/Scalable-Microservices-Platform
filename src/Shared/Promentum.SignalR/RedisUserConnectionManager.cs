using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.SignalR
{
    public class RedisUserConnectionManager : IUserConnectionManager
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly IDatabase _database;

        public RedisUserConnectionManager(IConnectionMultiplexer redis)
        {
            _redis = redis;
            _database = _redis.GetDatabase();
        }
        public bool IsConnectionExist(string userId)
        {
            return _database.KeyExists(userId);
        }
        public void AddUserConnection(string userId, string connectionId)
        {
            _database.SetAdd(userId, connectionId);
        }

        public void RemoveUserConnection(string userId, string connectionId)
        {
            _database.SetRemove(userId, connectionId);
        }

        public List<string> GetUserConnections(string userId)
        {
            return _database.SetMembers(userId).Select(v => v.ToString()).ToList();
        }
    }

}
