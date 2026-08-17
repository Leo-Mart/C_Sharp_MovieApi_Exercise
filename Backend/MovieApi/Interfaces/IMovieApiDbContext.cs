using Microsoft.EntityFrameworkCore;
using MovieApi.Models;

namespace MovieApi.Interfaces
{
    public interface IMovieApiDbContext
    {
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Actor> Actors { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<MovieDetails> MovieDetails { get; set; }
        public DbSet<Review> Reviews { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
