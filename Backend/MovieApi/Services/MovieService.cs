using Microsoft.EntityFrameworkCore;
using MovieApi.DTOs;
using MovieApi.Interfaces;
using MovieApi.Mappers;
using MovieApi.Models;

namespace MovieApi.Services
{
    public class MovieService(IMovieApiDbContext context) : IMovieService
    {
        private readonly IMovieApiDbContext _context = context;

        public async Task<Movie?> CreateNewMovieAsync(MovieCreateDto movie)
        {
            var movieToSave = movie.ToMovieFromCreateDto();
            foreach (var actorId in movie.ActorIds)
            {
                var actor = await _context
                    .Actors.Where(a => a.Id == Guid.Parse(actorId))
                    .FirstOrDefaultAsync();
                if (actor == null)
                {
                    return null;
                }

                movieToSave.Actors.Add(actor);
            }

            foreach (var genreId in movie.GenreIds)
            {
                var genre = await _context
                    .Genres.Where(g => g.Id == Guid.Parse(genreId))
                    .FirstOrDefaultAsync();

                if (genre == null)
                {
                    return null;
                }
                movieToSave.Genres.Add(genre);
            }
            await _context.MovieDetails.AddAsync(movieToSave.MovieDetails);
            await _context.Movies.AddAsync(movieToSave);
            await _context.SaveChangesAsync();

            return movieToSave;
        }

        public async Task<Movie?> DeleteMovieAsync(Guid id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return null;
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            return movie;
        }

        public async Task<IEnumerable<MovieDto>> GetAllMovies(string? searchQuery, string? genre)
        {
            var collection = _context.Movies as IQueryable<Movie>;

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim();

                collection = collection.Where(m =>
                    m.Title.ToLower().Contains(searchQuery.ToLower())
                );
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                searchQuery = genre.Trim();

                collection = collection.Where(m =>
                    m.Genres.Any(g => g.Name.ToLower() == genre.ToLower())
                );
            }

            var collectionToReturn = await collection.Select(m => m.ToDtoFromMovie()).ToListAsync();

            return collectionToReturn;
        }

        public async Task<Movie?> GetMovieByIdAsync(Guid id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return null;
            }

            return movie;
        }

        public async Task<MovieDetailDto?> GetMovieDetailsAsync(Guid id)
        {
            var movieWithDetails = await _context
                .Movies.Include(r => r.Reviews)
                .Include(a => a.Actors)
                .Include(g => g.Genres)
                .Include(r => r.Reviews)
                .Include(m => m.MovieDetails)
                .Where(m => m.Id == id)
                .FirstOrDefaultAsync();

            if (movieWithDetails == null)
            {
                return null;
            }

            return movieWithDetails.ToDetailDtoFromMovie();
        }

        public async Task<Movie?> UpdateMovieAsync(Guid id, MovieUpdateDto movie)
        {
            var movieFromDb = await _context.Movies.FirstOrDefaultAsync(a => a.Id == id);

            if (movieFromDb == null)
            {
                return null;
            }

            movieFromDb.Title = movie.Title;
            movieFromDb.Year = movie.Year;
            movieFromDb.Duration = movie.Duration;

            await _context.SaveChangesAsync();

            return movieFromDb;
        }
    }
}
