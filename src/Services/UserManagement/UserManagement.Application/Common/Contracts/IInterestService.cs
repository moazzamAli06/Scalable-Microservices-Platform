using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common.Models.UserInterest;

namespace UserManagement.Application.Common.Contracts
{
    public interface IInterestService
    {
        Task<PagedResponse<InterestDto>> GetInterestsAsync(int pageNumber, int pageSize);
        Task<ApiResponse<InterestDto>> GetInterestByIdAsync(Guid id);
        Task<ApiResponse<InterestDto>> CreateInterestAsync(InterestDto interestDto);
        Task<ApiResponse<InterestDto>> UpdateInterestAsync(InterestDto interestDto);
        Task<ApiResponse<bool>> DeleteInterestAsync(Guid id);
        Task<ApiResponse<string>> UpdateInterestImage(Guid interestId, IFormFile? image);
        Task<bool> RemoveImage(Guid interestId);
    }
}
