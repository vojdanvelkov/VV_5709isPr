using ComputerStoreApiEF.BLL.Common;
using ComputerStoreApiEF.BLL.DTOs;

namespace ComputerStoreApiEF.BLL.Interfaces
{
    public interface IBasketService
    {
        Task<ServiceResult<BasketResponse>> CalculateDiscountAsync(BasketRequest request);
    }
}
