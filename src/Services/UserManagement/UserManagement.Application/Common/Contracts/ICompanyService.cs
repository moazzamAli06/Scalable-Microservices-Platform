using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Application.Common.Dtos;
using UserManagement.Application.Common.Dtos.Request;
using Microsoft.AspNetCore.Http;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICompanyService
    {
        Task<PagedResponse<CompanyResponse>> GetCompaniesAsync(int pageNumber, int pageSize);
        Task<ApiResponse<CompanyResponse>> GetCompanyByIdAsync(Guid id);
        Task<ApiResponse<CompanyResponse>> GetCompanyByNameAsync(string companyName);
        Task<ApiResponse<List<CompanyResponse>>> GetUserCompaniesAsync(Guid userId);
        Task<bool> IsCompanyExist(string companyName);
        Task<ApiResponse<CompanyResponse>> CreateCompanyAsync(CreateCompanyRequest model);
        Task<ApiResponse<CompanyResponse>> UpdateCompanyAsync(UpdateCompanyRequest model);
        Task<ApiResponse<bool>> DeleteCompanyAsync(Guid id);
        Task<ApiResponse<string>> UpdateProfileImage(Guid userId, IFormFile? image);
        Task<ApiResponse<bool>> RemoveImage(Guid companayId);
    }
}
