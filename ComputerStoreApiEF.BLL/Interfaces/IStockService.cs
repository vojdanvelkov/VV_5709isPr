using ComputerStoreApiEF.BLL.Common;
using ComputerStoreApiEF.BLL.DTOs;

namespace ComputerStoreApiEF.BLL.Interfaces
{
    public interface IStockService
    {
        Task<ServiceResult<StockResponse>> GetByProductIdAsync(int productId);
        Task<ServiceResult<StockResponse>> AddOrUpdateAsync(StockRequest request);
    }
}
