using ComputerStoreApiEF.DAL.Entities;

namespace ComputerStoreApiEF.DAL.Interfaces
{
    public interface IStockRepository
    {
        Task<Stock?> GetByProductIdAsync(int productId);
        Task<Stock> AddOrUpdateAsync(Stock stock);
    }
}
