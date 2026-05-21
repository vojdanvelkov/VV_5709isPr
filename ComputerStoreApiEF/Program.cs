using Microsoft.EntityFrameworkCore;
using ComputerStoreApiEF.DAL.Context;
using ComputerStoreApiEF.DAL.Interfaces;
using ComputerStoreApiEF.DAL.Repositories;
using ComputerStoreApiEF.BLL.Interfaces;
using ComputerStoreApiEF.BLL.Services;

namespace ComputerStoreApiEF.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Computer Store API EF",
                    Version = "v1",
                    Description = "CRUD API for Categories, Products, Stock, and Basket Discounts"
                });
            });

            // DbContext
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Repositories
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IStockRepository, StockRepository>();

            // Services
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IStockService, StockService>();
            builder.Services.AddScoped<IBasketService, BasketService>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                Console.WriteLine("Connection string in use: " + builder.Configuration.GetConnectionString("DefaultConnection"));
                context.Database.Migrate();
                await DbInitializer.SeedAsync(context);
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Computer Store API EF v1");
                });
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
