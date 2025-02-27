using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Infrastructure.Services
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
            //var userId = Context.UserIdentifier;
            _logger.LogInformation("Try to connect networkhub. {0}", Context.User?.Identity?.Name);
            var userId = Context.UserIdentifier;
            //var userId = Context.User?.Identity?.Name; // Access authenticated user's identity
            await _userConnectionManager.AddUserConnectionAsync(userId, Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = Context.UserIdentifier;
            _userConnectionManager.RemoveUserConnection(userId, Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }

}
