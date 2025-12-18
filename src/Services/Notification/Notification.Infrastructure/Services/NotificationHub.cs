using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Notification.Application.Common.Contracts;
using Notification.Application.Common.Dtos;
using Promentum.Shared.Common.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Infrastructure.Services
{
    [Authorize]
    public class NotificationHub : BaseHub, INotificationHub
    {
        public NotificationHub(ISignalrRedisCacheService userConnectionManager, ILogger<NotificationHub> logger)
            : base(userConnectionManager, logger)
        {
        }

        public async Task SendNotificationToUser(string userId, NotificationDto message)
        {
            var connections = await _userConnectionManager.GetUserConnectionsAsync(userId);
            foreach (var connection in connections)
            {
                if(this.Clients == null)
                {
                    _logger.LogWarning("Clients is null in NotificationHub");
                    continue;
                }
                else
                    await this.Clients.Client(connection).SendAsync("ReceiveNotification", message);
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
