using Microsoft.EntityFrameworkCore;
using IndexApp.Models;

namespace IndexApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Замените "YourServerName" на имя вашего SQL Server
            // Замените "YourDatabaseName" на имя вашей базы данных
            optionsBuilder.UseSqlServer(@"Server=LAPTOP-LHA4UGI7;Database=Marketplace1;Trusted_Connection=True;");
        }
    }
}