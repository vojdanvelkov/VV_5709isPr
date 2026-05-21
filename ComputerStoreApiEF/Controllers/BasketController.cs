using ComputerStoreApiEF.BLL.DTOs;
using ComputerStoreApiEF.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComputerStoreApiEF.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketController : ControllerBase
    {
        private readonly IBasketService _service;

        public BasketController(IBasketService service)
        {
            _service = service;
        }

        [HttpPost("calculate-discount")]
        [ProducesResponseType(typeof(BasketResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        public async Task<IActionResult> CalculateDiscount(BasketRequest request)
        {
            var result = await _service.CalculateDiscountAsync(request);
            if (result.Success) return Ok(result.Data);
            return StatusCode(result.StatusCode, new { error = result.ErrorMessage });
        }
    }
}
