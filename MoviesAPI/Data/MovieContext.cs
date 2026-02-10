using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using MoviesAPI.Entities;

namespace MoviesAPI.Data
{
    public class MovieContext(DbContextOptions<MovieContext> options) : DbContext(options) 
   {
        public DbSet<Movie> Movies { get; set; }

        public DbSet<Genre> Genres { get; set; }

        //method to seed data into database
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Genre>().HasData(
             new Genre { Id = 1, Name = "Action"},
             new Genre { Id = 2, Name = "Fantasy"},
             new Genre { Id = 3, Name = "Romance"},
             new Genre { Id = 4 , Name = "Horror"}
             );
            modelBuilder.Entity<Movie>().HasData(
              new Movie { Id = 1, Name = "The Dark Knight", GenreId = 1, Price = 12.33M, ReleaseDate = new DateOnly(2026,6,2)},
              new Movie { Id = 2, Name = "The Matrix", GenreId = 2, Price = 12.33M, ReleaseDate = new DateOnly(2026, 6, 2) },
              new Movie { Id = 3, Name = "The Lord of Rings: The Two Towers", GenreId = 3, Price = 12.33M, ReleaseDate = new DateOnly(2026, 6, 2) },
              new Movie { Id = 4, Name = "The Lord of Rings", GenreId = 4, Price = 12.33M, ReleaseDate = new DateOnly(2026, 6, 2) }
            );
        }
    }
}


