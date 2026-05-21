using Moq;
using Xunit;
using ComputerStoreApiEF.BLL.Services;
using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.DAL.Entities;
using ComputerStoreApiEF.DAL.Interfaces;

namespace ComputerStoreApiEF.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockProductRepo;
        private readonly Mock<ICategoryRepository> _mockCategoryRepo;
        private readonly Mock<IStockRepository> _mockStockRepo;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _mockProductRepo = new Mock<IProductRepository>();
            _mockCategoryRepo = new Mock<ICategoryRepository>();
            _mockStockRepo = new Mock<IStockRepository>();
            _service = new ProductService(_mockProductRepo.Object, _mockCategoryRepo.Object, _mockStockRepo.Object);
        }

        [Fact]
        public async Task Create_WithValidRequest_ReturnsCreated()
        {
            var category = new Category { Id = 1, Name = "CPU" };
            _mockCategoryRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);
            _mockProductRepo.Setup(r => r.AddAsync(It.IsAny<Product>())).ReturnsAsync((Product p) => p);
            _mockStockRepo.Setup(r => r.AddOrUpdateAsync(It.IsAny<Stock>())).ReturnsAsync((Stock s) => s);

            var request = new ProductRequest { Name = "Intel Core i9", Price = 500, CategoryId = 1, Quantity = 5 };
            var result = await _service.CreateAsync(request);

            Assert.True(result.Success);
            Assert.Equal("Intel Core i9", result.Data!.Name);
            Assert.Equal(5, result.Data!.Quantity);
        }

        [Fact]
        public async Task Create_WithInvalidCategory_ReturnsFail()
        {
            _mockCategoryRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Category?)null);

            var request = new ProductRequest { Name = "Intel Core i9", Price = 500, CategoryId = 999, Quantity = 5 };
            var result = await _service.CreateAsync(request);

            Assert.False(result.Success);
            Assert.Equal("Category not found", result.ErrorMessage);
        }
    }
}
