using ComputerStoreApiEF.BLL.Common;
using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.BLL.Interfaces;
using ComputerStoreApiEF.DAL.Entities;
using ComputerStoreApiEF.DAL.Interfaces;
using System.Collections;

namespace ComputerStoreApiEF.BLL.Services
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _repo;
        private readonly IProductRepository _productRepo;

        public StockService(IStockRepository repo, IProductRepository productRepo)
        {
            _repo = repo;
            _productRepo = productRepo;
        }

        public async Task<ServiceResult<StockResponse>> GetByProductIdAsync(int productId)
        {
            var stock = await _repo.GetByProductIdAsync(productId);
            if (stock == null)
                return ServiceResult<StockResponse>.Fail("Stock not found", 404);

            return ServiceResult<StockResponse>.Ok(new StockResponse
            {
                ProductId = stock.ProductId,
                ProductName = stock.Product.Name,
                Quantity = stock.Quantity
            });
        }

        public async Task<ServiceResult<StockResponse>> AddOrUpdateAsync(StockRequest request)
        {
            var product = await _productRepo.GetByIdAsync(request.ProductId);
            if (product == null)
                return ServiceResult<StockResponse>.Fail("Product not found", 404);

            var stock = await _repo.AddOrUpdateAsync(new Stock
            {
                ProductId = request.ProductId,
                Quantity = request.Quantity
            });

            return ServiceResult<StockResponse>.Ok(new StockResponse
            {
                ProductId = stock.ProductId,
                ProductName = product.Name,
                Quantity = stock.Quantity
            });
        }
    }
}
