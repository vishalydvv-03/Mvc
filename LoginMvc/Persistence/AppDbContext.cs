using LoginMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoginMvc.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
