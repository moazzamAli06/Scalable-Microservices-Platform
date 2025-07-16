using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common.Models.CompanyCategory;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICompanyCategoryService
    {
        Task<ApiResponse<IEnumerable<CompanyCategoryDto>>> GetAllByCompanyIdAsync(Guid companyId);
        Task<ApiResponse<List<CompanyCategoryDto>>> CreateCompanyCategoryAsync(Guid companyId, List<Guid> CategoryIds);
        Task<ApiResponse<CompanyCategoryDto>> UpdateCompanyCategoriesAsync(CompanyCategoryDto CompanyCategoryDto);
        Task<ApiResponse<List<CompanyCategoryDto>>> UpdateCompanyCategoriesAsync(Guid companyId, List<Guid> CategoryIds);
        Task<ApiResponse<bool>> DeleteCompanyCategoriesAsync(Guid userId, Guid CategoryId);
    }
}
