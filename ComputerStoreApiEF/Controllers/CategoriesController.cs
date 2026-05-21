using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComputerStoreApiEF.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategoryResponse>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result.Data);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CategoryResponse), 201)]
        [ProducesResponseType(typeof(object), 400)]
        public async Task<IActionResult> Create(CategoryRequest request)
        {
            var result = await _service.CreateAsync(request);
            if (result.Success) return StatusCode(result.StatusCode, result.Data);
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CategoryResponse), 200)]
        [ProducesResponseType(typeof(object), 404)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result.Success) return Ok(result.Data);
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CategoryResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        public async Task<IActionResult> Update(int id, CategoryRequest request)
        {
            var result = await _service.UpdateAsync(id, request);
            if (result.Success) return Ok(result.Data);
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(object), 404)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (result.Success) return NoContent();
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });
        }
    }
}
