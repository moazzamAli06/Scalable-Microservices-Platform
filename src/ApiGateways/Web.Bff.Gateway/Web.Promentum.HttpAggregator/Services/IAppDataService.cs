using Promentum.Shared.utility;
using Web.Promentum.HttpAggregator.Models;

namespace Web.Promentum.HttpAggregator.Services
{
    public interface IAppDataService
    {
        Task<PagedResponse<UserDto>> GetUsersAsync();
    }
}
