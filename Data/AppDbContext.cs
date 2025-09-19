using Microsoft.EntityFrameworkCore;
using MvcWebApp.Models;

namespace MvcWebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed initial data
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Books" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 1200, CategoryId = 1 },
                new Product { Id = 2, Name = "Headphones", Price = 150, CategoryId = 1 },
                new Product { Id = 3, Name = "C# Programming Book", Price = 40, CategoryId = 2 }
            );
        }
    }
}
