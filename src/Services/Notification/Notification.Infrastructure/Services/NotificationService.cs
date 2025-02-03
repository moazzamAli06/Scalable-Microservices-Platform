using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Notification.Application.Common.Contracts;
using Notification.Application.Common.Dtos;
using Notification.Application.Common.Dtos.Response;
using Notification.Persistence;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Infrastructure.Services
{
    public class NotificationService:INotificationService
    {
        private readonly IHubContext<NotificationHub> _notificationHubContext;
        private readonly NotificationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(IHubContext<NotificationHub> notificationHubContext, NotificationDbContext context, ILogger<NotificationService> logger, IMapper mapper)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _notificationHubContext = notificationHubContext;
        }

        public async Task NotifyUserAsync(string userId, string message)
        {
            await _notificationHubContext.Clients.User(userId).SendAsync("ReceiveNotification", message);
        }

        public async Task<PagedResponse<NotificationDto>> GetNotificationsAsync(string userId, int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Fetching notifications for user {UserId}", userId);

                var userGuid = Guid.Parse(userId); // Avoid parsing inside LINQ for performance.
                var skipCount = (pageNumber - 1) * pageSize;

                // Fetch paginated data and total records in a single query for efficiency.
                var notificationsQuery = _context.Notifications
                    .Where(n => n.ReceiverId == userGuid && !n.IsDeleted);

                var totalRecords = await notificationsQuery.CountAsync();

                var notifications = await notificationsQuery
                    .OrderByDescending(n => n.CreatedOn)
                    .Skip(skipCount)
                    .Take(pageSize)
                    .ToListAsync();

                var result = _mapper.Map<IEnumerable<NotificationDto>>(notifications);

                await MarkReadNotificationsAsync(notifications);

                return new PagedResponse<NotificationDto>(result, pageNumber, pageSize, totalRecords);

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching notifications: {ex.Message}");
                throw new ApiException("Error fetching notifications", 500);
            }
        }

        public async Task<ApiResponse<NotificationDto>> GetNotificationByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Fetching notification with ID {id}");

                var notification = await _context.Notifications.SingleOrDefaultAsync(n => n.Id == id && !n.IsDeleted);

                if (notification == null)
                {
                    _logger.LogWarning($"Notification with ID {id} not found");
                    return new ApiResponse<NotificationDto>(false, "Notification not found", null);
                }

                var notificationDto = _mapper.Map<NotificationDto>(notification);
                return new ApiResponse<NotificationDto>(true, "Notification retrieved successfully", notificationDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching notification with ID {id}: {ex.Message}");
                throw new ApiException("Error fetching notification", 500);
            }
        }

        public async Task<ApiResponse<NotificationDto>> CreateNotificationAsync(NotificationDto notificationDto)
        {
            try
            {
                _logger.LogInformation("Creating notification");

                var notification = _mapper.Map<Notification.Domain.Entities.Notification>(notificationDto); // Assuming you have a Notification entity
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

                var createdNotificationDto = _mapper.Map<NotificationDto>(notification);
                return new ApiResponse<NotificationDto>(true, "Notification created successfully", createdNotificationDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating notification: {ex.Message}");
                throw new ApiException("Error creating notification", 500);
            }
        }

        public async Task<ApiResponse<NotificationDto>> UpdateNotificationAsync(NotificationDto notificationDto)
        {
            try
            {
                _logger.LogInformation($"Updating notification with ID {notificationDto.Id}");

                var notification = await _context.Notifications.SingleOrDefaultAsync(n => n.Id == notificationDto.Id && !n.IsDeleted);

                if (notification == null)
                {
                    _logger.LogWarning($"Notification with ID {notificationDto.Id} not found");
                    return new ApiResponse<NotificationDto>(false, "Notification not found", null);
                }

                _mapper.Map(notificationDto, notification);
                await _context.SaveChangesAsync();

                var updatedNotificationDto = _mapper.Map<NotificationDto>(notification);
                return new ApiResponse<NotificationDto>(true, "Notification updated successfully", updatedNotificationDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating notification with ID {notificationDto.Id}: {ex.Message}");
                throw new ApiException("Error updating notification", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteNotificationAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting notification with ID {id}");

                var notification = await _context.Notifications.SingleOrDefaultAsync(n => n.Id == id && !n.IsDeleted);

                if (notification == null)
                {
                    _logger.LogWarning($"Notification with ID {id} not found");
                    return new ApiResponse<bool>(false, "Notification not found", false);
                }

                notification.IsDeleted = true;
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Notification deleted successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting notification with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting notification", 500);
            }
        }

        private async Task<bool> MarkReadNotificationsAsync(List<Notification.Domain.Entities.Notification> notifications)
        {
            try
            {
                foreach(var item in notifications)
                {
                    item.IsRead = true;
                }

                _context.Notifications.UpdateRange(notifications);

                return await _context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
