using UserManagement.Application.Common.Models.Company;
using UserManagement.Application.Common.Models.User;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICompanyIndustryService
    {
        Task<ApiResponse<IEnumerable<CompanyIndustryDto>>> GetAllByCompanyIdAsync(Guid companyId);
        Task<ApiResponse<CompanyIndustryDto>> GetCompanyIndustriesByIdAsync(Guid id);
        Task<ApiResponse<IEnumerable<CompanyIndustryDto>>> GetCompanyIndustriesByCompanyIdAsync(Guid companyId);
        Task<ApiResponse<CompanyIndustryDto>> CreateCompanyIndustriesAsync(CompanyIndustryDto CompanyIndustryDto);
        Task<ApiResponse<CompanyIndustryDto>> UpdateCompanyIndustriesAsync(CompanyIndustryDto CompanyIndustryDto);
        Task<ApiResponse<List<CompanyIndustryDto>>> UpdateCompanyIndustriesAsync(Guid companyId, List<Guid> IndustryIds);
        Task<ApiResponse<bool>> DeleteCompanyIndustriesAsync(Guid userId, Guid IndustryId);

    }

}