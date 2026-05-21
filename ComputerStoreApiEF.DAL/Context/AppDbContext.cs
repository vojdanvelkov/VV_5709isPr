using ComputerStoreApiEF.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections;

namespace ComputerStoreApiEF.DAL.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Stock> Stocks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name).IsRequired();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Name).IsRequired();
                entity.Property(p => p.Price)
                      .IsRequired()
                      .HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Stock>(entity =>
            {
                entity.Property(s => s.Quantity).IsRequired();
            });
        }
    }
}
