using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICompanyService
    {
        Task<PagedResponse<CompanyDto>> GetCompaniesAsync(int pageNumber, int pageSize);
        Task<ApiResponse<CompanyDto>> GetCompanyByIdAsync(Guid id);
        Task<ApiResponse<CompanyDto>> GetCompanyByNameAsync(string companyName);
        Task<bool> IsCompanyExist(string companyName);
        Task<ApiResponse<CompanyDto>> CreateCompanyAsync(CompanyDto companyDto);
        Task<ApiResponse<CompanyDto>> UpdateCompanyAsync(CompanyDto companyDto);
        Task<ApiResponse<bool>> DeleteCompanyAsync(Guid id);
    }
}
