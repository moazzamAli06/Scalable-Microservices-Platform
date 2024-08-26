using Microsoft.AspNetCore.SignalR;
using Promentum.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Infrastructure.Services
{
    public class NotificationHub : BaseHub
    {
        public NotificationHub(IUserConnectionManager userConnectionManager)
            : base(userConnectionManager)
        {
        }

        public async Task SendNotificationToUser(string userId, string message)
        {
            var connections = _userConnectionManager.GetUserConnections(userId);
            foreach (var connection in connections)
            {
                await Clients.Client(connection).SendAsync("ReceiveNotification", message);
            }
        }
    }

    //public class MessageHub : BaseHub
    //{
    //    public MessageHub(IUserConnectionManager userConnectionManager)
    //        : base(userConnectionManager)
    //    {
    //    }

    //    public async Task SendMessageToUser(string userId, string message)
    //    {
    //        var connections = _userConnectionManager.GetUserConnections(userId);
    //        foreach (var connection in connections)
    //        {
    //            await Clients.Client(connection).SendAsync("ReceiveMessage", message);
    //        }
    //    }
    //}


}
