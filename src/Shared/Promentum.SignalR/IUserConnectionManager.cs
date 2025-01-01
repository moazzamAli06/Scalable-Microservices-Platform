using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.SignalR
{
    public interface IUserConnectionManager
    {
        bool IsConnectionExist(string userId);
        void AddUserConnection(string userId, string connectionId);
        void RemoveUserConnection(string userId, string connectionId);
        List<string> GetUserConnections(string userId);
    }
}
