namespace ComputerStoreApiEF.BLL.DTOs
{
    public class BasketRequest
    {
        public List<BasketItemRequest> Items { get; set; } = new();
    }

    public class BasketItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
