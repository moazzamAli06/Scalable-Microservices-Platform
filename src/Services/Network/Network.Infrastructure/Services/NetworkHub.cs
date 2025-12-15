using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Network.Application.Common.Contracts;
using Network.Domain.Entities;
using Promentum.Shared.Common.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.Services
{
    [Authorize]
    public class NetworkHub : BaseHub
    {
        private readonly ILogger<NetworkHub> _logger;
        private readonly IUserService _userService;
        public NetworkHub(ISignalrRedisCacheService userConnectionManager,
            IUserService userService,
            ILogger<NetworkHub> logger)
            : base(userConnectionManager, logger)
        {
            this._logger = logger;
            this._userService = userService;
        }
        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;

            if (userId != null)
            {
                // Check if the user already had any active connections before this one
                var alreadyConnected = _userConnectionManager.IsConnectionExist(userId);

                // Register this connection in Redis (BaseHub)
                await base.OnConnectedAsync();

                // Only broadcast online when this is the first active connection
                if (!alreadyConnected)
                {
                    var response = await this._userService.GetConnectedUsersAsync(new Guid(userId));
                    foreach (var connection in response)
                    {
                        await this.Clients.User(connection.Id.ToString()).SendAsync("UserIsOnline", userId);
                    }
                }
            }
            else
            {
                await base.OnConnectedAsync();
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier;

            // Let BaseHub remove this specific connection from Redis
            await base.OnDisconnectedAsync(exception);

            // Only when no connections remain, broadcast offline
            if (userId != null && !_userConnectionManager.IsConnectionExist(userId))
            {
                var response = await _userService.GetConnectedUsersAsync(new Guid(userId));
                foreach (var connection in response)
                {
                    await Clients.User(connection.Id.ToString()).SendAsync("UserIsOffline", userId);
                }
            }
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
