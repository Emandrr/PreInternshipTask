using Microsoft.EntityFrameworkCore;
using PSQLListener.DataAccess.Models;

namespace PSQLListener.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
        public DbSet<User> Users => Set<User>();
    }
}
