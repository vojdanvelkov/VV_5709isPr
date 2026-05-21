using ComputerStoreApiEF.BLL.Common;
using ComputerStoreApiEF.BLL.DTOs;

namespace ComputerStoreApiEF.BLL.Interfaces
{
    public interface IProductService
    {
        Task<ServiceResult<List<ProductResponse>>> GetAllAsync();
        Task<ServiceResult<ProductResponse>> GetByIdAsync(int id);
        Task<ServiceResult<ProductResponse>> CreateAsync(ProductRequest request);
        Task<ServiceResult<ProductResponse>> UpdateAsync(int id, ProductRequest request);
        Task<ServiceResult<bool>> DeleteAsync(int id);
    }
}
