using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.SignalR
{
    public abstract class BaseHub : Hub
    {
        protected readonly IUserConnectionManager _userConnectionManager;

        public BaseHub(IUserConnectionManager userConnectionManager)
        {
            _userConnectionManager = userConnectionManager;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            _userConnectionManager.AddUserConnection(userId, Context.ConnectionId);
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
