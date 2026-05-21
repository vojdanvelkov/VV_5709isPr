using ComputerStoreApiEF.BLL.Common;
using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.BLL.Interfaces;
using ComputerStoreApiEF.DAL.Entities;
using ComputerStoreApiEF.DAL.Interfaces;
using System.Collections;

namespace ComputerStoreApiEF.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IStockRepository _stockRepo;

        public ProductService(IProductRepository repo, ICategoryRepository categoryRepo, IStockRepository stockRepo)
        {
            _repo = repo;
            _categoryRepo = categoryRepo;
            _stockRepo = stockRepo;
        }

        public async Task<ServiceResult<List<ProductResponse>>> GetAllAsync()
        {
            var products = await _repo.GetAllAsync();
            var responses = products.Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CategoryName = p.Category.Name,
                Quantity = p.Stock?.Quantity ?? 0
            }).ToList();
            return ServiceResult<List<ProductResponse>>.Ok(responses);
        }

        public async Task<ServiceResult<ProductResponse>> GetByIdAsync(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null) return ServiceResult<ProductResponse>.Fail("Product not found", 404);

            return ServiceResult<ProductResponse>.Ok(new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryName = product.Category.Name,
                Quantity = product.Stock?.Quantity ?? 0
            });
        }

        public async Task<ServiceResult<ProductResponse>> CreateAsync(ProductRequest request)
        {
            var category = await _categoryRepo.GetByIdAsync(request.CategoryId);
            if (category == null) return ServiceResult<ProductResponse>.Fail("Category not found", 404);

            var product = await _repo.AddAsync(new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CategoryId = category.Id
            });

            await _stockRepo.AddOrUpdateAsync(new Stock { ProductId = product.Id, Quantity = request.Quantity });

            return ServiceResult<ProductResponse>.Created(new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryName = category.Name,
                Quantity = request.Quantity
            });
        }

        public async Task<ServiceResult<ProductResponse>> UpdateAsync(int id, ProductRequest request)
        {
            var category = await _categoryRepo.GetByIdAsync(request.CategoryId);
            if (category == null) return ServiceResult<ProductResponse>.Fail("Category not found", 404);

            var updated = await _repo.UpdateAsync(new Product
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                CategoryId = category.Id
            });
            if (updated == null) return ServiceResult<ProductResponse>.Fail("Product not found", 404);

            await _stockRepo.AddOrUpdateAsync(new Stock { ProductId = updated.Id, Quantity = request.Quantity });

            return ServiceResult<ProductResponse>.Ok(new ProductResponse
            {
                Id = updated.Id,
                Name = updated.Name,
                Description = updated.Description,
                Price = updated.Price,
                CategoryName = category.Name,
                Quantity = request.Quantity
            });
        }

        public async Task<ServiceResult<bool>> DeleteAsync(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            return deleted ? ServiceResult<bool>.Ok(true) : ServiceResult<bool>.Fail("Product not found", 404);
        }
    }
}
