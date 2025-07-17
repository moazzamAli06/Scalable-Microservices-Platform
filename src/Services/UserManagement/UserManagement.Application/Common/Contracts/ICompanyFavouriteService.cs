using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.CompanyFavourite;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICompanyFavouriteService
    {
        Task<ApiResponse<IEnumerable<CompanyFavouriteDto>>> GetAllByUserIdAsync(Guid userId);
        Task<ApiResponse<CompanyFavouriteDto>> GetByCompanyIdAndUserIdAsync(Guid companyId, Guid userId);
        Task<ApiResponse<CompanyFavouriteDto>> CreateCompanyFavouriteAsync(CompanyFavouriteDto CompanyFavouriteDto);
        Task<ApiResponse<bool>> DeleteCompanyFavouriteAsync(Guid companyId, Guid userId);
        Task<ApiResponse<CompanyFavouriteDto>> UpdateCompanyFavouriteAsync(CompanyFavouriteDto companyFavouriteDto);
    }
}
