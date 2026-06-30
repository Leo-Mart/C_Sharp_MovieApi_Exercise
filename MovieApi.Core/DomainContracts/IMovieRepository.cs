

using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs;
using MovieApi.Core.Models;

namespace MovieApi.Core.DomainContracts
{
    public interface IMovieRepository
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(Guid movieId);
        Task<Movie?> GetMovieDetailsAsync(Guid movieId);
        Task<bool> MovieExistsAsync(Guid movieId);
        Task<bool> MovieExistsByNameAsync(string movieName);
        Task<Movie?> AddNewMovieAsync(Movie movie);
        Task<Movie> UpdateMovieAsync(Movie movieToUpdate, MovieUpdateDto movieUpdateDto);
        Task<Movie> PatchMovie(Movie movieFromDb, MoviePatchDto moviePatchDto);
        Task<Movie?> DeleteMovieAsync(Movie movie);
    }
}