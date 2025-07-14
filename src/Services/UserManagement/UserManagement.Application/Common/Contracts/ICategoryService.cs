using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.Category;

namespace UserManagement.Application.Common.Contracts
{
    public interface ICategoryService
    {
        Task<ApiResponse<PagedResponse<CategoryDto>>> GetCategoriesAsync(int pageNumber, int pageSize);
        Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(Guid id);
        Task<ApiResponse<CategoryDto>> CreateCategoryAsync(CategoryDto categoryDto);
        Task<ApiResponse<CategoryDto>> UpdateCategoryAsync(CategoryDto categoryDto);
        Task<ApiResponse<bool>> DeleteCategoryAsync(Guid id);
    }
}
