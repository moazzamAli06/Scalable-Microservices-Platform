using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Common.Contract
{
    public interface ISignalrRedisCacheService
    {
        void AddUserConnection(string userId, string connectionId);
        void RemoveUserConnection(string userId, string connectionId);
        Task<List<string>> GetUserConnections(string userId);
        bool IsConnectionExist(string userId);
    }
}
