using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Application.Common.Dtos;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Common.Dtos.Request;

namespace UserManagement.Application.Common.Contracts
{
    public interface IUserService
    {
        Task<PagedResponse<UserReponse>> SearchUsersAsync(int pageNumber, int pageSize, string? query);
        Task<PagedResponse<UserReponse>> GetUsersAsync(int pageNumber, int pageSize);
        Task<IList<UserReponse>> GetUsersAsync();
        Task<ApiResponse<UserReponse>> GetUserByIdAsync(Guid id);
        Task<ApiResponse<UserReponse>> CreateUserAsync(UserRequest model);
        Task<ApiResponse<UserReponse>> UpdateUserAsync(UserRequest model);
        Task<ApiResponse<string>> UpdateProfileImage(Guid userId, IFormFile? image);
        Task<ApiResponse<bool>> UpdateSensitiveProfileFieldVisbility(Guid userId, SensitiveProfileFields sensitiveProfileFields, Visibility status);
        Task<ApiResponse<bool>> RemoveImage(Guid userId);
        Task<ApiResponse<bool>> DeleteUserAsync(Guid id);
    }
}
