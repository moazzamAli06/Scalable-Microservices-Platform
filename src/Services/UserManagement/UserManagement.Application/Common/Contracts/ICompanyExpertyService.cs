using UserManagement.Application.Common.Dtos;
using UserManagement.Application.Common.Dtos.Response;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICompanyExpertyService
    {
        Task<ApiResponse<IEnumerable<CompanyExpertyDto>>> GetAllByCompanyIdAsync(Guid companyId);
        Task<ApiResponse<CompanyExpertyDto>> GetCompanyExpertyByIdAsync(Guid id);
        Task<ApiResponse<IEnumerable<CompanyExpertyDto>>> GetCompanyExpertyByCompanyIdAsync(Guid companyId);
        Task<ApiResponse<CompanyExpertyDto>> CreateCompanyExpertyAsync(CompanyExpertyDto companyExpertyDto);
        Task<ApiResponse<CompanyExpertyDto>> UpdateCompanyExpertyAsync(CompanyExpertyDto companyExpertyDto);
        Task<ApiResponse<List<CompanyExpertyDto>>> UpdateCompanyExpertiesAsync(Guid companyId, List<Guid> expertyIds);
        Task<ApiResponse<bool>> DeleteCompanyExpertyAsync(Guid userId, Guid expertyId);

    }

}