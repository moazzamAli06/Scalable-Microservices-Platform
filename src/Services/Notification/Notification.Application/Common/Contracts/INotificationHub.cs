using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Application.Common.Contracts
{
    public interface INotificationHub
    {
        Task SendNotificationToUser(string userId, string message);
    }
}
