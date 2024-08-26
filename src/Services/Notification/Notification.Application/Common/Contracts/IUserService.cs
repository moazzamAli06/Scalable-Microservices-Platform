using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Notification.Application.Common.Dtos.Response;
using Notification.Application.Common.Dtos;

namespace Notification.Application.Common.Contracts
{
    public interface IUserService
    {
        Task<PagedResponse<UserDto>> GetUsersAsync(int pageNumber, int pageSize);
        Task<ApiResponse<UserDto>> GetUserByIdAsync(int id);
        Task<ApiResponse<UserDto>> CreateUserAsync(UserDto userDto);
        Task<ApiResponse<UserDto>> UpdateUserAsync(UserDto userDto);
        Task<ApiResponse<bool>> DeleteUserAsync(int id);
    }
}
