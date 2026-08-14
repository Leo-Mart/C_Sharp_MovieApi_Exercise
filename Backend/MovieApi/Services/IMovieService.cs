using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Services
{
    public interface IMovieService
    {
        Task<Movie?> GetMovieByIdAsync(Guid id);
        Task<IEnumerable<MovieDto>> GetAllMovies();
        Task<MovieDetailDto?> GetMovieDetailsAsync(Guid id);
        Task<Movie?> UpdateMovieAsync(Guid id, MovieUpdateDto movie);
        Task<Movie?> CreateNewMovieAsync(MovieCreateDto movie);
        Task<Movie?> DeleteMovieAsync(Guid id);
    }
}