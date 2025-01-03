using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Common.Contract
{
    public interface IRedisCache
    {
        Task<bool> KeyExistsAsync(RedisKey key);
        Task<bool> StringSetAsync(RedisKey key, RedisValue value);
        Task<RedisValue> StringGetAsync(RedisKey key);
        Task<bool> KeyDeleteAsync(RedisKey key);
    }
}
