using Microsoft.EntityFrameworkCore;

namespace Mission07_Mitton.Models
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options)
            : base(options)
        {
        }

        // Table for movie records entered through the app.
        public DbSet<Movie> Movies { get; set; }
        // Lookup table for movie categories shown in the UI.
        public DbSet<Category> Categories { get; set; }
    }
}