using MovieApi.Interfaces;
using MovieApi.Models;

namespace MovieApi.Services
{
    public class GenreService(MovieApiDbContext context) : IGenreService
    {
        private readonly IMovieApiDbContext _context = context;

        public async Task<IEnumerable<Genre>> GetAllGenresAsync()
        {
            return _context
                .Genres.Select(g => new Genre
                {
                    Id = g.Id,
                    Name = g.Name,
                    Description = g.Description,
                })
                .ToList();
        }
    }
}
