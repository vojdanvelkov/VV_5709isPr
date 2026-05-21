using Moq;
using Xunit;
using ComputerStoreApiEF.BLL.Services;
using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.DAL.Entities;
using ComputerStoreApiEF.DAL.Interfaces;

namespace ComputerStoreApiEF.Tests.Services
{
    public class StockServiceTests
    {
        private readonly Mock<IStockRepository> _mockStockRepo;
        private readonly Mock<IProductRepository> _mockProductRepo;
        private readonly StockService _service;

        public StockServiceTests()
        {
            _mockStockRepo = new Mock<IStockRepository>();
            _mockProductRepo = new Mock<IProductRepository>();
            _service = new StockService(_mockStockRepo.Object, _mockProductRepo.Object);
        }

        [Fact]
        public async Task GetByProductId_WhenExists_ReturnsStock()
        {
            var product = new Product { Id = 1, Name = "Intel Core i9" };
            var stock = new Stock { ProductId = 1, Product = product, Quantity = 10 };
            _mockStockRepo.Setup(r => r.GetByProductIdAsync(1)).ReturnsAsync(stock);

            var result = await _service.GetByProductIdAsync(1);

            Assert.True(result.Success);
            Assert.Equal(10, result.Data!.Quantity);
        }

        [Fact]
        public async Task GetByProductId_WhenNotExists_ReturnsFail()
        {
            _mockStockRepo.Setup(r => r.GetByProductIdAsync(999)).ReturnsAsync((Stock?)null);

            var result = await _service.GetByProductIdAsync(999);

            Assert.False(result.Success);
            Assert.Equal("Stock not found", result.ErrorMessage);
        }

        [Fact]
        public async Task AddOrUpdate_WithValidProduct_ReturnsStockResponse()
        {
            var product = new Product { Id = 1, Name = "Intel Core i9" };
            _mockProductRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
            _mockStockRepo.Setup(r => r.AddOrUpdateAsync(It.IsAny<Stock>())).ReturnsAsync((Stock s) => s);

            var request = new StockRequest { ProductId = 1, Quantity = 5 };
            var result = await _service.AddOrUpdateAsync(request);

            Assert.True(result.Success);
            Assert.Equal(5, result.Data!.Quantity);
        }

        [Fact]
        public async Task AddOrUpdate_WithInvalidProduct_ReturnsFail()
        {
            _mockProductRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

            var request = new StockRequest { ProductId = 999, Quantity = 5 };
            var result = await _service.AddOrUpdateAsync(request);

            Assert.False(result.Success);
            Assert.Equal("Product not found", result.ErrorMessage);
        }
    }
}
