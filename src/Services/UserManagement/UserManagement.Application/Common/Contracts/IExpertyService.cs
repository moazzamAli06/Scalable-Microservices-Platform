using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.Application.Common.Contracts
{
    public interface IIndustryService
    {
        Task<ApiResponse<PagedResponse<IndustryDto>>> GetIndustriesAsync(int pageNumber, int pageSize);
        Task<ApiResponse<IndustryDto>> GetIndustryByIdAsync(Guid id);
        Task<ApiResponse<IndustryDto>> CreateIndustryAsync(IndustryDto IndustryDto);
        Task<ApiResponse<IndustryDto>> UpdateIndustryAsync(IndustryDto IndustryDto);
        Task<ApiResponse<bool>> DeleteIndustryAsync(Guid id);
    }
}
