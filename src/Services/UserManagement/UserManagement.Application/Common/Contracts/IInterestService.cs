using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.Application.Common.Contracts
{
    public interface IInterestService
    {
        Task<PagedResponse<InterestDto>> GetInterestsAsync(int pageNumber, int pageSize);
        Task<ApiResponse<InterestDto>> GetInterestByIdAsync(Guid id);
        Task<ApiResponse<InterestDto>> CreateInterestAsync(InterestDto interestDto);
        Task<ApiResponse<InterestDto>> UpdateInterestAsync(InterestDto interestDto);
        Task<ApiResponse<bool>> DeleteInterestAsync(Guid id);
    }
}
