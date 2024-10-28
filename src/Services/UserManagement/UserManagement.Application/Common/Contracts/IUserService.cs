using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Application.Common.Dtos;
using Microsoft.AspNetCore.Http;

namespace UserManagement.Application.Common.Contracts
{
    public interface IUserService
    {
        Task<PagedResponse<UserDto>> GetUsersAsync(int pageNumber, int pageSize);
        Task<ApiResponse<UserDto>> GetUserByIdAsync(Guid id);
        Task<ApiResponse<UserDto>> CreateUserAsync(UserDto userDto);
        Task<ApiResponse<UserDto>> UpdateUserAsync(UserDto userDto);
        Task<ApiResponse<string>> UpdateProfileImage(Guid userId, IFormFile? image);
        Task<ApiResponse<bool>> UpdateSensitiveProfileFieldVisbility(Guid userId, SensitiveProfileFields sensitiveProfileFields, bool status);
        Task<bool> RemoveImage(Guid userId);
        Task<ApiResponse<bool>> DeleteUserAsync(Guid id);
    }
}
