// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Add DbSets here as you create models, e.g.:
        // public DbSet<Order> Orders { get; set; }
    }
}