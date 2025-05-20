using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Polly;
using Promentum.Shared.Common.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.Services
{
    public abstract class BaseHub : Hub
    {
        protected readonly ILogger<BaseHub> _logger;
        protected readonly ISignalrRedisCacheService _userConnectionManager;

        public BaseHub(ISignalrRedisCacheService userConnectionManager, ILogger<BaseHub> logger)
        {
            _userConnectionManager = userConnectionManager;
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            // Get the authenticated user's ID
            var userId = Context.UserIdentifier;

            // Add the user connection
            await ConnectionAsync(userId);

            // Notify all clients that the user is online
            //await IsOnlineAsync(userId);

            // Call the base method
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Get the authenticated user's ID
            var userId = Context.UserIdentifier;

            // Remove the user connection
            await RemoveConnectionAsync(userId);

            // Notify all clients that the user is offline
            //await IsOfflineAsync(userId);

            // Call the base method
            await base.OnDisconnectedAsync(exception);
        }

        private async Task ConnectionAsync(string? userId)
        {
            if (userId != null)
            {
                await _userConnectionManager.AddUserConnectionAsync(userId, Context.ConnectionId);
            }
        }

        private async Task RemoveConnectionAsync(string? userId)
        {
            if (userId != null)
            {
                await _userConnectionManager.RemoveUserConnection(userId, Context.ConnectionId);
            }
        }

        private async Task IsOnlineAsync(string? userId)
        {
            if (userId != null)
            {
                await Clients.All.SendAsync("UserIsOnline", userId);
            }
        }

        private async Task IsOfflineAsync(string? userId)
        {
            if (userId != null)
            {
                await Clients.All.SendAsync("UserIsOffline", userId);
            }
        }
    }

}
