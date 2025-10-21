using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using UserManagement.Application.Common.Models.Request.Company;
using UserManagement.Application.Common.Models.Response.Company;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICompanyService
    {

        Task<PagedResponse<CompanyFilterResponse>> GetFilteredCompaniesAsync(CompanyFilterRequest request);
        Task<PagedResponse<CompanyResponse>> GetCompaniesAsync(int pageNumber, int pageSize);
        Task<ApiResponse<CompanyResponse>> GetCompanyByIdAsync(Guid id, Guid userId);
        Task<ApiResponse<CompanyResponse>> GetCompanyByCvrNumberAsync(string cvrNumber, Guid userId);
        Task<ApiResponse<CompanyResponse>> GetCompanyByNameAsync(string companyName);
        Task<PagedResponse<CompanyResponse>> GetUserCompaniesAsync(Guid userId, int pageNumber, int pageSize);
        Task<bool> IsCompanyExist(string companyName);
        Task<ApiResponse<Guid>> CreateCompanyClaim(Guid companyId, Guid userId);
        Task<ApiResponse<Guid>> CreateCompanyAssociation(Guid companyId, Guid userId, AssociatedUserType type);
        Task<ApiResponse<CompanyResponse>> CreateCompanyAsync(CreateCompanyRequest model);
        Task<ApiResponse<CompanyResponse>> UpdateCompanyAsync(UpdateCompanyRequest model);
        Task<ApiResponse<bool>> DeleteCompanyAsync(Guid id);
        Task<ApiResponse<string>> UpdateProfileImage(Guid userId, IFormFile? image);
        Task<ApiResponse<bool>> UpdateCompanyOwner(Guid companyId, Guid userId);
        Task<ApiResponse<bool>> RemoveImage(Guid companayId);
    }
}
