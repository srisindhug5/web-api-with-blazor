using Microsoft.EntityFrameworkCore;
using MoviesAPI.Data;
using MoviesAPI.Entities;
using System.Runtime.CompilerServices;

namespace MoviesAPI.Endpoints
{
    public static class MoviesEndpoints
    {
        public static RouteGroupBuilder MapMoviesEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("movies");

            group.MapGet("/", async (MovieContext movieContext)  => await movieContext.Movies.Include("Genre").ToListAsync());

            group.MapGet("/{id}", async (MovieContext movieContext, int id) => await movieContext.Movies.Include("Genre").FirstOrDefaultAsync(x => x.Id == id));

            group.MapPost("/", async (Movie movie, MovieContext movieContext) =>
            {
                movie.Genre = await movieContext.Genres.FirstOrDefaultAsync(x => x.Id == movie.GenreId);
                movieContext.Movies.Add(movie);
                await movieContext.SaveChangesAsync();
                return Results.Created($"/movies/{movie.Id}", movie);
            });

            return group;
        }
    }
}
