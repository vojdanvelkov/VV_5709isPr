using ComputerStoreApiEF.BLL.Common;
using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.BLL.Interfaces;
using ComputerStoreApiEF.DAL.Interfaces;

namespace ComputerStoreApiEF.BLL.Services
{
    public class BasketService : IBasketService
    {
        private readonly IProductRepository _productRepo;
        private readonly IStockRepository _stockRepo;

        public BasketService(IProductRepository productRepo, IStockRepository stockRepo)
        {
            _productRepo = productRepo;
            _stockRepo = stockRepo;
        }

        public async Task<ServiceResult<BasketResponse>> CalculateDiscountAsync(BasketRequest basket)
        {
            decimal total = 0M;
            decimal discount = 0M;

            foreach (var item in basket.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product == null)
                    return ServiceResult<BasketResponse>.Fail($"Product {item.ProductId} not found", 404);

                var stock = await _stockRepo.GetByProductIdAsync(item.ProductId);
                if (stock == null || stock.Quantity < item.Quantity)
                    return ServiceResult<BasketResponse>.Fail($"Not enough stock for {product.Name}", 400);

                total += product.Price * item.Quantity;
            }

            var grouped = basket.Items.GroupBy(i =>
            {
                var product = _productRepo.GetByIdAsync(i.ProductId).Result;
                return product!.CategoryId;
            });

            foreach (var group in grouped)
            {
                if (group.Count() > 1)
                {
                    foreach (var item in group)
                    {
                        var product = await _productRepo.GetByIdAsync(item.ProductId);

                        discount += product!.Price * 0.05M;
                    }
                }
            }

            var response = new BasketResponse
            {
                TotalPrice = total,
                DiscountApplied = discount,
                FinalPrice = total - discount,
                Message = discount > 0 ? "Discount applied" : "No discount applied"
            };

            return ServiceResult<BasketResponse>.Ok(response);
        }
    }
}
