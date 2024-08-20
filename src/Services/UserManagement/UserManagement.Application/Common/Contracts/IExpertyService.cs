using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.Application.Common.Contracts
{
    public interface IExpertyService
    {
        Task<ApiResponse<PagedResponse<ExpertyDto>>> GetExperitiesAsync(int pageNumber, int pageSize);
        Task<ApiResponse<ExpertyDto>> GetExpertyByIdAsync(Guid id);
        Task<ApiResponse<ExpertyDto>> CreateExpertyAsync(ExpertyDto expertyDto);
        Task<ApiResponse<ExpertyDto>> UpdateExpertyAsync(ExpertyDto expertyDto);
        Task<ApiResponse<bool>> DeleteExpertyAsync(Guid id);
    }
}
