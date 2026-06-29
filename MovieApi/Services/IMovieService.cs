
using MovieApi.Core.DTOs;
using MovieApi.Core.Models;

namespace MovieApi.Services
{
    public interface IMovieService
    {
        Task<MovieEntity?> GetMovieByIdAsync(Guid id);
        Task<IEnumerable<MovieDto>> GetAllMovies();
        Task<MovieDetailDto?> GetMovieDetailsAsync(Guid id);
        Task<MovieEntity?> UpdateMovieAsync(Guid id, MovieUpdateDto movie);
        Task<MovieEntity?> CreateNewMovieAsync(MovieCreateDto movie);
        Task<MovieEntity?> DeleteMovieAsync(Guid id);
    }
}