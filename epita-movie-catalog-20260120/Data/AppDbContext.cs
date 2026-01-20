using epita_movie_catalog_20260120.Models;
using Microsoft.EntityFrameworkCore;

namespace epita_movie_catalog_20260120.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
}

