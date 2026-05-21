using Moq;
using Xunit;
using ComputerStoreApiEF.BLL.Services;
using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.DAL.Entities;
using ComputerStoreApiEF.DAL.Interfaces;

namespace ComputerStoreApiEF.Tests.Services
{
    public class BasketServiceTests
    {
        private readonly Mock<IProductRepository> _mockProductRepo;
        private readonly Mock<IStockRepository> _mockStockRepo;
        private readonly BasketService _service;

        public BasketServiceTests()
        {
            _mockProductRepo = new Mock<IProductRepository>();
            _mockStockRepo = new Mock<IStockRepository>();
            _service = new BasketService(_mockProductRepo.Object, _mockStockRepo.Object);
        }

        [Fact]
        public async Task CalculateDiscount_TwoSameCategoryProducts_AppliesDiscount()
        {
            var category = new Category { Id = 1, Name = "CPU" };
            var product = new Product { Id = 1, Name = "Intel Core i9", Price = 500, Category = category };
            var stock = new Stock { ProductId = 1, Product = product, Quantity = 10 };

            _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
            _mockStockRepo.Setup(r => r.GetByProductIdAsync(1)).ReturnsAsync(stock);

            var basket = new BasketRequest
            {
                Items = new List<BasketItemRequest>
                {
                    new BasketItemRequest { ProductId = 1, Quantity = 2 }
                }
            };

            var result = await _service.CalculateDiscountAsync(basket);

            Assert.True(result.Success);
            Assert.True(result.Data!.DiscountApplied > 0);
            Assert.Equal(500 * 2 - (500 * 0.05M), result.Data!.TotalPrice);
        }

        [Fact]
        public async Task CalculateDiscount_NotEnoughStock_ReturnsFail()
        {
            var category = new Category { Id = 1, Name = "CPU" };
            var product = new Product { Id = 1, Name = "Intel Core i9", Price = 500, Category = category };
            var stock = new Stock { ProductId = 1, Product = product, Quantity = 1 };

            _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
            _mockStockRepo.Setup(r => r.GetByProductIdAsync(1)).ReturnsAsync(stock);

            var basket = new BasketRequest
            {
                Items = new List<BasketItemRequest>
                {
                    new BasketItemRequest { ProductId = 1, Quantity = 5 }
                }
            };

            var result = await _service.CalculateDiscountAsync(basket);

            Assert.False(result.Success);
            Assert.Equal("Not enough stock for Intel Core i9", result.ErrorMessage);
        }

        [Fact]
        public async Task CalculateDiscount_ProductNotFound_ReturnsFail()
        {
            _mockProductRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

            var basket = new BasketRequest
            {
                Items = new List<BasketItemRequest>
                {
                    new BasketItemRequest { ProductId = 999, Quantity = 1 }
                }
            };

            var result = await _service.CalculateDiscountAsync(basket);

            Assert.False(result.Success);
            Assert.Equal("Product 999 not found", result.ErrorMessage);
        }
    }
}
