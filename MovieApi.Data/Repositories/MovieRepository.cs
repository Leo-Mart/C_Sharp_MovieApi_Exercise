using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Models;
using MovieApi.Core.Interfaces;
using MovieApi.Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Data.Repositories
{
  public class MovieRepository(IMovieApiDbContext context) : IMovieRepository
  {
    private readonly IMovieApiDbContext _context = context;

    public async Task<Movie?> AddNewMovieAsync(Movie movie)
    {      
      await _context.MovieDetails.AddAsync(movie.MovieDetails);
      await _context.Movie.AddAsync(movie);

      return movie;
    }

    public async Task<Movie?> DeleteMovieAsync(Movie movie)
    { 
      _context.Movie.Remove(movie);

      return movie;
    }

    public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
    {
      return await _context.Movie.ToListAsync();
    }

    public async Task<Movie?> GetMovieByIdAsync(Guid id)
    {
      var movie = await _context.Movie.FindAsync(id);

      return movie;
    }

    public async Task<Movie?> GetMovieDetailsAsync(Guid movieId)
    {
      var movieWithDetails = await _context.Movie
                    .Include(r => r.Reviews)
                    .Include(a => a.Actors)
                    .Include(g => g.Genres)
                    .Include(r => r.Reviews)
                    .Include(m => m.MovieDetails)
                    .Where(m => m.Id == movieId)
                    .FirstOrDefaultAsync();     

      return movieWithDetails;
    }

    public async Task<bool> MovieExistsAsync(Guid id)
    {
      return await _context.Movie.AnyAsync(m => m.Id == id);
    }

    public async Task<bool> MovieExistsByNameAsync(string movieName)
    {
      var cleanedName = movieName.Trim().ToLower();
      return await _context.Movie.Where(m => m.Title.ToLower() == cleanedName).AnyAsync();
    }

    public async Task<Movie> UpdateMovieAsync(Movie movieToUpdate, MovieUpdateDto movieUpdateDto)
    {
      movieToUpdate.Title = movieUpdateDto.Title;
      movieToUpdate.Year = movieUpdateDto.Year;
      movieToUpdate.Duration = movieUpdateDto.Duration;
    
      return movieToUpdate;
    }

    public async Task<Movie> PatchMovie(Movie movieFromDb, MoviePatchDto moviePatchDto)
    {
      movieFromDb.Title = moviePatchDto.Title;
      movieFromDb.Year = moviePatchDto.Year;
      movieFromDb.Duration = moviePatchDto.Duration;
      movieFromDb.MovieDetails.Budget = moviePatchDto.MovieDetails.Budget;
      movieFromDb.MovieDetails.Language = moviePatchDto.MovieDetails.Language;
      movieFromDb.MovieDetails.Synopsis = moviePatchDto.MovieDetails.Synopsis;

      return movieFromDb;
    }
  }
}