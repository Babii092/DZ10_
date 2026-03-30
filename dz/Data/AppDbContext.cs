using Microsoft.EntityFrameworkCore;
using CatsApi.Models;

namespace CatsApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cat> Cats => Set<Cat>();
    }
}
