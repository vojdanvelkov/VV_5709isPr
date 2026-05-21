namespace ComputerStoreApiEF.BLL.DTOs
{
    public class StockResponse
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public int Quantity { get; set; }
    }
}
