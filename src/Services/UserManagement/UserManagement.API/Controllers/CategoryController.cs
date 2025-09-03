using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.Category;
using UserManagement.Application.Common.Models.User;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(ICategoryService groupService, ILogger<CategoryController> logger)
        {
            _categoryService = groupService;
            _logger = logger;
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetCategoriesAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("API call: GetCategorys with pageNumber: {PageNumber}, pageSize: {PageSize}", pageNumber, pageSize);

            var result = await _categoryService.GetCategoriesAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCategoryById(Guid id)
        {
            _logger.LogInformation("API call: GetCategoryById with ID: {CategoryId}", id);

            var result = await _categoryService.GetCategoryByIdAsync(id);
            if (!result.Success)
            {
                _logger.LogWarning("Category not found for ID: {CategoryId}", id);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto groupDto)
        {
            _logger.LogInformation("API call: CreateCategory with Name: {CategoryName}", groupDto.Name);

            var result = await _categoryService.CreateCategoryAsync(groupDto);
            return CreatedAtAction(nameof(GetCategoryById), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] CategoryDto groupDto)
        {
            if (id != groupDto.Id)
            {
                _logger.LogWarning("ID mismatch in UpdateCategory. Route ID: {RouteId}, DTO ID: {DtoId}", id, groupDto.Id);
                return BadRequest("ID mismatch");
            }

            _logger.LogInformation("API call: UpdateCategory with ID: {CategoryId}", id);

            var result = await _categoryService.UpdateCategoryAsync(groupDto);
            if (!result.Success)
            {
                _logger.LogWarning("Failed to update category with ID: {CategoryId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            _logger.LogInformation("API call: DeleteCategory with ID: {CategoryId}", id);

            var result = await _categoryService.DeleteCategoryAsync(id);
            if (!result.Success)
            {
                _logger.LogWarning("Failed to delete category with ID: {CategoryId}, Reason: {Reason}", id, result.Message);
                return NotFound(result.Message);
            }

            return NoContent();
        }
    }
}
