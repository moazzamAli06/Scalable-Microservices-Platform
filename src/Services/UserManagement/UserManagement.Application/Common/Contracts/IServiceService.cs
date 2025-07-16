using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.Service;
using UserManagement.Application.Common.Models.User;

namespace UserManagement.Application.Common.Contracts
{
    public interface IServiceService
    {
        Task<ApiResponse<PagedResponse<ServiceDto>>> GetServicesAsync(int pageNumber, int pageSize);
        Task<ApiResponse<ServiceDto>> GetServiceByIdAsync(Guid id);
        Task<ApiResponse<ServiceDto>> CreateServiceAsync(ServiceDto serviceDto);
        Task<ApiResponse<ServiceDto>> UpdateServiceAsync(ServiceDto serviceDto);
        Task<ApiResponse<bool>> DeleteServiceAsync(Guid id);
    }
}
