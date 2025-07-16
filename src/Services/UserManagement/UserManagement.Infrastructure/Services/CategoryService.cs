using AutoMapper;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Persistence;
using Microsoft.EntityFrameworkCore;
using UserManagement.Domain.Entities;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Models.Category;

namespace UserManagement.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(UserManagementDbContext context, IMapper mapper, ILogger<CategoryService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<PagedResponse<CategoryDto>>> GetCategoriesAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Fetching categories");

                var paginatedList = await _context.Categories.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Interests.CountAsync();
                var CategoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(paginatedList);
                return new ApiResponse<PagedResponse<CategoryDto>>(true, "Categories retrieved successfully", new PagedResponse<CategoryDto>(CategoryDtos, pageNumber, pageSize, totalRecords));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching categories: {ex.Message}");
                throw new ApiException("Error fetching categories", 500);
            }
        }

        public async Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Fetching category with ID {id}");

                var category = await _context.Categories.SingleOrDefaultAsync(g => g.Id == id);

                if (category == null)
                {
                    _logger.LogWarning($"Category with ID {id} not found");
                    return new ApiResponse<CategoryDto>(false, "Category not found", null);
                }

                var CategoryDto = _mapper.Map<CategoryDto>(category);
                return new ApiResponse<CategoryDto>(true, "Category retrieved successfully", CategoryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching category with ID {id}: {ex.Message}");
                throw new ApiException("Error fetching category", 500);
            }
        }

        public async Task<ApiResponse<CategoryDto>> CreateCategoryAsync(CategoryDto CategoryDto)
        {
            try
            {
                _logger.LogInformation("Creating category");

                var category = _mapper.Map<Category>(CategoryDto);
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                var createdCategoryDto = _mapper.Map<CategoryDto>(category);
                return new ApiResponse<CategoryDto>(true, "Category created successfully", createdCategoryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating category: {ex.Message}");
                throw new ApiException("Error creating category", 500);
            }
        }

        public async Task<ApiResponse<CategoryDto>> UpdateCategoryAsync(CategoryDto CategoryDto)
        {
            try
            {
                _logger.LogInformation($"Updating category with ID {CategoryDto.Id}");

                var category = await _context.Categories.SingleOrDefaultAsync(g => g.Id == CategoryDto.Id);

                if (category == null)
                {
                    _logger.LogWarning($"Category with ID {CategoryDto.Id} not found");
                    return new ApiResponse<CategoryDto>(false, "Category not found", null);
                }

                _mapper.Map(CategoryDto, category);
                await _context.SaveChangesAsync();

                var updatedCategoryDto = _mapper.Map<CategoryDto>(category);
                return new ApiResponse<CategoryDto>(true, "Category updated successfully", updatedCategoryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating category with ID {CategoryDto.Id}: {ex.Message}");
                throw new ApiException("Error updating category", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteCategoryAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting category with ID {id}");

                var category = await _context.Categories.SingleOrDefaultAsync(g => g.Id == id);

                if (category == null)
                {
                    _logger.LogWarning($"Category with ID {id} not found");
                    return new ApiResponse<bool>(false, "Category not found", false);
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Category deleted successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting category with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting category", 500);
            }
        }
    }

}
