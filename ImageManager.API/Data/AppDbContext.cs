using Microsoft.EntityFrameworkCore;
using ImageManager.API.Models;

namespace ImageManager.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Image> Images { get; set; }

    }
}