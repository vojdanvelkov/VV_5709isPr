using ComputerStoreApiEF.DAL.Context;
using ComputerStoreApiEF.DAL.Entities;
using ComputerStoreApiEF.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComputerStoreApiEF.DAL.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly AppDbContext _context;

        public StockRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Stock?> GetByProductIdAsync(int productId)
        {
            return await _context.Stocks
                .Include(s => s.Product)
                .FirstOrDefaultAsync(s => s.ProductId == productId);
        }

        public async Task<Stock> AddOrUpdateAsync(Stock stock)
        {
            var existing = await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == stock.ProductId);
            if (existing == null)
            {
                _context.Stocks.Add(stock);
            }
            else
            {
                existing.Quantity = stock.Quantity;
            }
            await _context.SaveChangesAsync();
            return stock;
        }
    }
}
