using Microsoft.AspNetCore.JsonPatch;
using MovieApi.Core.DTOs;
using MovieApi.Core.Models;


namespace MovieApi.Contracts.Contracts
{
    public interface IMovieService
    {
        Task<(IEnumerable<MovieDto>, IPaginationMetaData)> GetAllMovies(int pageNumber, int pageSize);
        Task<MovieDto?> GetMovieById(Guid id);
        Task<MovieDetailDto?> GetMovieWithDetails(Guid id);
        Task<bool> DoesMovieExist(Guid id);
        Task<Movie?> AddNewMovie(MovieCreateDto movie);
        Task<MovieDto?> UpdateMovie(Guid movieId, MovieUpdateDto movieUpdateDto);
        Task<MovieDetailDto?> PatchMovieAndDetails(Guid movieId, JsonPatchDocument<MoviePatchDto> moviePatch);
        Task<MovieDto?> DeleteMovie(Guid movieId);

    }
}