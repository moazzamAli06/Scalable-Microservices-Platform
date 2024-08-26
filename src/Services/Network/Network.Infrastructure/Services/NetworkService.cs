using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.Services
{
    public class NetworkService
    {
        private readonly IHubContext<NetworkHub> _notificationHubContext;

        public NetworkService(IHubContext<NetworkHub> notificationHubContext)
        {
            _notificationHubContext = notificationHubContext;
        }

        public async Task SendMessageAsync(string userId, string message)
        {
            await _notificationHubContext.Clients.User(userId).SendAsync("ReceiveMessage", message);
        }
    }
}
