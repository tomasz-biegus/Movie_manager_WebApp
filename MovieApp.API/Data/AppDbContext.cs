using Microsoft.EntityFrameworkCore;
using MovieApp.Shared;

namespace MovieApp.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Movie> Movies { get; set; }
    }
}