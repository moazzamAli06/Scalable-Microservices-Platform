using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Common.Contract
{
    public interface ISignalrRedisCacheService
    {
        Task AddUserConnectionAsync(string userId, string connectionId);
        Task<bool> RemoveUserConnectionAsync(string userId);
        Task RemoveUserConnection(string userId, string connectionId);
        Task<List<string>> GetUserConnectionsAsync(string userId);
        bool IsConnectionExist(string userId);
    }
}
