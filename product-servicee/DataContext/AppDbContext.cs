using Microsoft.EntityFrameworkCore;
using product_servicee.Models;
using System.Reflection.Emit;

namespace product_servicee.DataContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();


       


    }
}
