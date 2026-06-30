using Microsoft.EntityFrameworkCore;
using MovieApi.Core.Models;


namespace MovieApi.Core.Interfaces
{
    public interface IMovieApiDbContext
    {
        public DbSet<Movie> Movie { get; set; }
        public DbSet<Actor> Actors { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<MovieDetails> MovieDetails { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<User> Users { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}