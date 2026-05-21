using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComputerStoreApiEF.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : ControllerBase
    {
        private readonly IStockService _service;

        public StockController(IStockService service)
        {
            _service = service;
        }

        [HttpGet("{productId}")]
        [ProducesResponseType(typeof(StockResponse), 200)]
        [ProducesResponseType(typeof(object), 404)]
        public async Task<IActionResult> GetByProductId(int productId)
        {
            var result = await _service.GetByProductIdAsync(productId);
            if (result.Success) return Ok(result.Data);
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });
        }

        [HttpPost("add-or-update")]
        [ProducesResponseType(typeof(StockResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        public async Task<IActionResult> AddOrUpdate(StockRequest request)
        {
            var result = await _service.AddOrUpdateAsync(request);
            if (result.Success) return Ok(result.Data);
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });
        }
    }
}
