using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common.Models.UserInterest;

namespace UserManagement.Application.Common.Contracts
{
    public interface IUserInterestService
    {
        Task<PagedResponse<UserInterestDto>> GetUserInterestsAsync(int pageNumber, int pageSize);
        Task<ApiResponse<UserInterestDto>> GetUserInterestByIdAsync(Guid id);
        Task<ApiResponse<IEnumerable<UserInterestDto>>> GetUserInterestByUserIdAsync(Guid userId);
        Task<ApiResponse<List<UserInterestDto>>> UpdateUserInterestsAsync(Guid userId, List<Guid> interestIds);
        Task<ApiResponse<UserInterestDto>> CreateUserInterestAsync(UserInterestDto userInterestDto);
        Task<ApiResponse<UserInterestDto>> UpdateUserInterestAsync(UserInterestDto userInterestDto);
        Task<ApiResponse<bool>> DeleteUserInterestAsync(Guid userId, Guid interestId);
    }
}
