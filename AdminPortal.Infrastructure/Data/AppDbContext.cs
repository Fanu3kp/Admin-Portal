using Microsoft.EntityFrameworkCore;
using AdminPortal.Core.Entities;

namespace AdminPortal.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Customer> Customers => Set<Customer>();
    }
}
