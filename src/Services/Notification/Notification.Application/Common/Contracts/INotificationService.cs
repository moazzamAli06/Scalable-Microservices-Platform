using Notification.Application.Common.Dtos;
using Notification.Application.Common.Dtos.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Application.Common.Contracts
{
    public interface INotificationService
    {
        Task NotifyUserAsync(string userId, string message);
        Task<ApiResponse<IEnumerable<NotificationDto>>> GetNotificationsAsync(string userId,int pageNumber, int pageSize);
        Task<ApiResponse<NotificationDto>> GetNotificationByIdAsync(Guid id);
        Task<ApiResponse<NotificationDto>> CreateNotificationAsync(NotificationDto notificationDto);
        Task<ApiResponse<NotificationDto>> UpdateNotificationAsync(NotificationDto notificationDto);
        Task<ApiResponse<bool>> DeleteNotificationAsync(Guid id);
    }
}
