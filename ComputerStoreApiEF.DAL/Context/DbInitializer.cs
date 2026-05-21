using ComputerStoreApiEF.DAL.Entities;
using System.Collections;

namespace ComputerStoreApiEF.DAL.Context
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (!context.Categories.Any())
            {
                var cpuCategory = new Category { Name = "CPU", Description = "Processors" };
                var keyboardCategory = new Category { Name = "Keyboard", Description = "Input devices" };

                context.Categories.AddRange(cpuCategory, keyboardCategory);
                await context.SaveChangesAsync();

                var product1 = new Product { Name = "Intel Core i9-9900K", Price = 355M, Category = cpuCategory };
                var product2 = new Product { Name = "Razer BlackWidow Keyboard", Price = 47.2M, Category = keyboardCategory };


                context.Products.AddRange(product1, product2);
                await context.SaveChangesAsync();

                context.Stocks.AddRange(
                    new Stock { Product = product1, Quantity = 2 },
                    new Stock { Product = product2, Quantity = 10 }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
