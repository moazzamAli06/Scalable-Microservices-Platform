using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Enum;
using Network.Application.Common.Dtos.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Application.Common.Contracts
{
    public interface IUserService
    {

        Task<UserStatus> UserConnectionStatus(Guid currentUserId, Guid userId);
        Task<IEnumerable<Application.Common.Dtos.UserDto>> GetUncontactedUsersAsync(Guid userId, int pageNumber = 1, int pageSize = 2);
        Task<NetworkPagedResponse<UserDto>> GetConnectedUsersAsync(Guid userId, int pageNumber, int pageSize, string? query);
        Task<IEnumerable<Application.Common.Dtos.UserDto>> GetConnectedUsersAsync(Guid userId);
        Task<PagedResponse<UserDto>> SearchUsersAsync(Guid userId, int pageNumber, int pageSize, string? query, SortbyOrder orderType, SearchType searchType);
        Task<PagedResponse<UserDto>> GetUsersAsync(int pageNumber, int pageSize);
    }
}
