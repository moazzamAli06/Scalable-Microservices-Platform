using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Common.Models.Request.User;
using UserManagement.Application.Common.Models.Response.User;
using UserManagement.Application.Common.Models.User;

namespace UserManagement.Application.Common.Contracts
{
    public interface IUserService
    {
        Task<PagedResponse<UserReponse>> SearchUsersAsync(int pageNumber, int pageSize, string? query);
        Task<PagedResponse<UserReponse>> GetUsersAsync(int pageNumber, int pageSize);
        Task<IList<UserReponse>> GetUsersAsync();
        Task<ApiResponse<UserReponse>> GetUserByIdAsync(Guid id);
        Task<ApiResponse<UserReponse>> CreateUserAsync(UserRequest model);
        Task<ApiResponse<UserReponse>> UpdateUserAsync(Guid userId, UserRequest model);
        Task<ApiResponse<string>> UpdateProfileImage(Guid userId, IFormFile? image);
        Task<ApiResponse<bool>> UpdateSensitiveProfileFieldVisbility(Guid userId, SensitiveProfileFields sensitiveProfileFields, Visibility status);
        Task<ApiResponse<bool>> RemoveImage(Guid userId);
        Task<ApiResponse<bool>> DeleteUserAsync(Guid id);
    }
}
