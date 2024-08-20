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
        Task<ApiResponse<CompanyDto>> GetCompanyByIdAsync(int id);
        Task<ApiResponse<CompanyDto>> CreateCompanyAsync(CompanyDto companyDto);
        Task<ApiResponse<CompanyDto>> UpdateCompanyAsync(CompanyDto companyDto);
        Task<ApiResponse<bool>> DeleteCompanyAsync(int id);
    }
}
