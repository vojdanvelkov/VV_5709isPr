namespace ComputerStoreApiEF.BLL.DTOs
{
    public class BasketResponse
    {
        public decimal TotalPrice { get; set; }
        public decimal DiscountApplied { get; set; }
        public decimal FinalPrice { get; set; }
        public string? Message { get; set; }
    }
}
