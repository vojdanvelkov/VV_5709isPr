using ComputerStoreApiEF.BLL.Common;
using ComputerStoreApiEF.BLL.DTOs;

namespace ComputerStoreApiEF.BLL.Interfaces
{
    public interface ICategoryService
    {
        Task<ServiceResult<List<CategoryResponse>>> GetAllAsync();
        Task<ServiceResult<CategoryResponse>> GetByIdAsync(int id);
        Task<ServiceResult<CategoryResponse>> CreateAsync(CategoryRequest request);
        Task<ServiceResult<CategoryResponse>> UpdateAsync(int id, CategoryRequest request);
        Task<ServiceResult<bool>> DeleteAsync(int id);
    }
}
