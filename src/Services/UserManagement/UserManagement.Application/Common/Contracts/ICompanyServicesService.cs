using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.User;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICompanyServicesService
    {
         Task<PagedResponse<CompanyServiceDto>> GetCompanyServicesAsync(int pageNumber, int pageSize);
        Task<ApiResponse<CompanyServiceDto>> GetCompanyServiceByIdAsync(Guid serviceId);
        Task<ApiResponse<IEnumerable<CompanyServiceDto>>> GetCompanyServiceByUserIdAsync(Guid companyId);
        Task<ApiResponse<CompanyServiceDto>> CreateCompanyServiceAsync(CompanyServiceDto companyServiceDto);
        Task<ApiResponse<CompanyServiceDto>> UpdateCompanyServiceAsync(CompanyServiceDto companyServiceDto);
        Task<ApiResponse<List<CompanyServiceDto>>> UpdateCompanyServicesAsync(Guid companyId, List<Guid> serviceIds);
        Task<ApiResponse<bool>> DeleteCompanyServiceAsync(Guid companyId, Guid serviceId);
    }
}