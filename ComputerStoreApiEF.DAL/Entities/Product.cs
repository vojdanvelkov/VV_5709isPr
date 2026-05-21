using System.Collections;

namespace ComputerStoreApiEF.DAL.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public Stock Stock { get; set; } = null!;
    }
}
