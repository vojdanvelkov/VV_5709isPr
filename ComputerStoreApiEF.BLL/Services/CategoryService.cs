using ComputerStoreApiEF.BLL.Common;
using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.BLL.Interfaces;
using ComputerStoreApiEF.DAL.Entities;
using ComputerStoreApiEF.DAL.Interfaces;

namespace ComputerStoreApiEF.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<ServiceResult<List<CategoryResponse>>> GetAllAsync()
        {
            var categories = await _repo.GetAllAsync();
            var responses = categories.Select(c => new CategoryResponse
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            }).ToList();

            return ServiceResult<List<CategoryResponse>>.Ok(responses);
        }

        public async Task<ServiceResult<CategoryResponse>> GetByIdAsync(int id)
        {
            var category = await _repo.GetByIdAsync(id);
            if (category == null) return ServiceResult<CategoryResponse>.Fail("Category not found", 404);

            return ServiceResult<CategoryResponse>.Ok(new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            });
        }

        public async Task<ServiceResult<CategoryResponse>> CreateAsync(CategoryRequest request)
        {
            var category = await _repo.AddAsync(new Category
            {
                Name = request.Name,
                Description = request.Description
            });

            return ServiceResult<CategoryResponse>.Created(new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            });
        }

        public async Task<ServiceResult<CategoryResponse>> UpdateAsync(int id, CategoryRequest request)
        {
            var updated = await _repo.UpdateAsync(new Category
            {
                Id = id,
                Name = request.Name,
                Description = request.Description
            });
            if (updated == null) return ServiceResult<CategoryResponse>.Fail("Category not found", 404);

            return ServiceResult<CategoryResponse>.Ok(new CategoryResponse
            {
                Id = updated.Id,
                Name = updated.Name,
                Description = updated.Description
            });
        }

        public async Task<ServiceResult<bool>> DeleteAsync(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            return deleted ? ServiceResult<bool>.Ok(true) : ServiceResult<bool>.Fail("Category not found", 404);
        }
    }
}
