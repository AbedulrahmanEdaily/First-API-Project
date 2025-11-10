using First_API_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace First_API_Project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products  { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("server=.;database= api_12; Trusted_connection = true; TrustServerCertificate = true");
        }
    }
}
