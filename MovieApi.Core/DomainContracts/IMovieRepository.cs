

using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs;
using MovieApi.Core.Models;

namespace MovieApi.Core.DomainContracts
{
    public interface IMovieRepository
    {
        Task<IEnumerable<MovieDto>> GetAllMoviesAsync();
        Task<MovieEntity> GetMovieByIdAsync(Guid movieId);
        Task<MovieDetailDto?> GetMovieDetailsAsync(Guid movieId);
        Task<bool> MovieExistsAsync(Guid movieId);
        Task<MovieEntity?> AddNewMovieAsync(MovieCreateDto movie);
        Task<MovieEntity?> UpdateMovieAsync(Guid movieId, MovieUpdateDto movieUpdateDto);
        Task<MovieEntity?> DeleteMovieAsync(Guid movieId);
    }
}