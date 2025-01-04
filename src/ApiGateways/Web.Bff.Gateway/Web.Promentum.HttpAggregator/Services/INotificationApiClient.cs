using Web.Promentum.HttpAggregator.Models;

namespace Web.Promentum.HttpAggregator.Services
{
    public interface INotificationApiClient
    {
        Task<ApiResponse<PagedResponse<NotificationData>>> GetNotificationAsync(string userId, int? pageNumber, int? pageSize);
    }
}
