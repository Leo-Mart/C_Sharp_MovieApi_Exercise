using MovieApi.Core.DomainContracts;
using MovieApi.Core.Interfaces;
using MovieApi.Core.Models;

namespace MovieApi.Data.Repositories
{
  public class GenreRepository(IMovieApiDbContext context) : IGenreRepository
  {
    private readonly IMovieApiDbContext _context = context;

    public async Task<Genre?> GetGenreByIdAsync(Guid genreId)
    {
      var genre = await _context.Genres.FindAsync(genreId);
      return genre;
    }
  }
}