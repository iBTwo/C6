using Microsoft.EntityFrameworkCore;

namespace Bai1
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<UserInfo> UserInfos { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
