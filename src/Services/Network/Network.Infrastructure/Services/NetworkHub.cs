using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Promentum.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.Services
{
    [Authorize]
    public class NetworkHub : BaseHub
    {
        public NetworkHub(IUserConnectionManager userConnectionManager, ILogger<NetworkHub> logger)
            : base(userConnectionManager,logger)
        {
        }

        public async Task SendMessageToUser(string userId, string message)
        {
            var connections = _userConnectionManager.GetUserConnections(userId);
            foreach (var connection in connections)
            {
                await this.Clients.Client(connection).SendAsync("ReceiveMessage", message);
            }
        }
    }
}
