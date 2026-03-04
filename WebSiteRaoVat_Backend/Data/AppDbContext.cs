using Microsoft.EntityFrameworkCore;
using WebSiteRaoVat_Backend.Models;

namespace WebSite_rao_vat.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<AccountUser> AccountUsers { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
    }
}
