using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Contract;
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
        public NetworkHub(ISignalrRedisCacheService userConnectionManager, ILogger<NetworkHub> logger)
            : base(userConnectionManager,logger)
        {
        }

        public async Task SendMessageToUser(string userId, string message)
        {
            var connections = await _userConnectionManager.GetUserConnectionsAsync(userId);
            foreach (var connection in connections)
            {
                await this.Clients.Client(connection).SendAsync("ReceiveMessage", message);
            }
        }
    }
}
