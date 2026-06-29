using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs;
using MovieApi.Core.Models;
using MovieApi.Services.Services;

namespace MovieApi.Services.Contracts
{
    public interface IMovieService
    {
        Task<(IEnumerable<MovieDto>, PaginationMetaData)> GetAllMovies(int pageNumber, int pageSize);
        Task<MovieDto?> GetMovieById(Guid id);
        Task<MovieDetailDto?> GetMovieWithDetails(Guid id);
        Task<bool> DoesMovieExist(Guid id);
        Task<Movie?> AddNewMovie(MovieCreateDto movie);
        Task<MovieDto?> UpdateMovie(Guid movieId, MovieUpdateDto movieUpdateDto);
        Task<MovieDto?> DeleteMovie(Guid movieId);

    }
}