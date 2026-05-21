using Moq;
using Xunit;
using ComputerStoreApiEF.BLL.Services;
using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.DAL.Entities;
using ComputerStoreApiEF.DAL.Interfaces;

namespace ComputerStoreApiEF.Tests.Services
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _mockRepo;
        private readonly CategoryService _service;

        public CategoryServiceTests()
        {
            _mockRepo = new Mock<ICategoryRepository>();
            _service = new CategoryService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsListOfCategories()
        {
            var categories = new List<Category>
            {
                new() { Id = 1, Name = "CPU" },
                new() { Id = 2, Name = "Keyboard" }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(categories);

            var result = await _service.GetAllAsync();

            Assert.True(result.Success);
            Assert.Equal(2, result.Data!.Count);
        }

        [Fact]
        public async Task GetById_WhenExists_ReturnsCategory()
        {
            var category = new Category { Id = 1, Name = "CPU" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);

            var result = await _service.GetByIdAsync(1);

            Assert.True(result.Success);
            Assert.Equal("CPU", result.Data!.Name);
        }

        [Fact]
        public async Task GetById_WhenNotExists_ReturnsFail()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Category?)null);

            var result = await _service.GetByIdAsync(999);

            Assert.False(result.Success);
            Assert.Equal("Category not found", result.ErrorMessage);
        }

        [Fact]
        public async Task Create_WithValidRequest_ReturnsCreated()
        {
            var request = new CategoryRequest { Name = "GPU" };
            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Category>())).ReturnsAsync((Category c) => c);

            var result = await _service.CreateAsync(request);

            Assert.True(result.Success);
            Assert.Equal("GPU", result.Data!.Name);
        }

        [Fact]
        public async Task Create_WithMissingName_ReturnsFail()
        {
            var request = new CategoryRequest { Name = "" };

            var result = await _service.CreateAsync(request);

            Assert.False(result.Success);
            Assert.Equal("Name is required", result.ErrorMessage);
        }
    }
}
