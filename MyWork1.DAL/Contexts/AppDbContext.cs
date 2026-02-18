
using Microsoft.EntityFrameworkCore;
using MyWork1.DAL.Entities;

namespace MyWork1.DAL.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options)
        : base(options)
        {
        }
        public DbSet<Sher> Shers { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
