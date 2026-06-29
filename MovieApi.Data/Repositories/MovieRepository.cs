using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Models;
using MovieApi.Core.Interfaces;
using MovieApi.Core.DTOs;
using MovieApi.Data.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Data.Repositories
{
  public class MovieRepository(IMovieApiDbContext context) : IMovieRepository
  {
    private readonly IMovieApiDbContext _context = context;

    public async Task<MovieEntity?> AddNewMovieAsync(MovieCreateDto movie)
    {
      var movieToSave = movie.ToMovieFromCreateDto();
      foreach (var actorId in movie.ActorIds)
      {
        var actor = await _context.Actors.Where(a => a.Id == Guid.Parse(actorId)).FirstOrDefaultAsync();
        if (actor == null)
        {
          return null;
        }

        movieToSave.Actors.Add(actor);
      }

      foreach (var genreId in movie.GenreIds)
      {
        var genre = await _context.Genres.Where(g => g.Id == Guid.Parse(genreId)).FirstOrDefaultAsync();

        if (genre == null)
        {
          return null;
        }
        movieToSave.Genres.Add(genre);
      }
      await _context.MovieDetails.AddAsync(movieToSave.MovieDetails);
      await _context.Movie.AddAsync(movieToSave);
      await _context.SaveChangesAsync();

      return movieToSave;
    }

    public async Task<MovieEntity?> DeleteMovieAsync(Guid id)
    {
      var movie = await _context.Movie.FindAsync(id);
      if (movie == null)
      {
        return null;
      }

      _context.Movie.Remove(movie);
      await _context.SaveChangesAsync();

      return movie;
    }

    public async Task<IEnumerable<MovieDto>> GetAllMoviesAsync()
    {
      return await _context.Movie.Select(m => m.ToDtoFromMovie()).ToListAsync();
    }

    public async Task<MovieEntity> GetMovieByIdAsync(Guid id)
    {
      var movie = await _context.Movie.FindAsync(id);

      if (movie == null)
      {
        return null;
      }

      return movie;
    }

    public async Task<MovieDetailDto?> GetMovieDetailsAsync(Guid movieId)
    {
      var movieWithDetails = await _context.Movie
                    .Include(r => r.Reviews)
                    .Include(a => a.Actors)
                    .Include(g => g.Genres)
                    .Include(r => r.Reviews)
                    .Include(m => m.MovieDetails)
                    .Where(m => m.Id == movieId)
                    .FirstOrDefaultAsync();

      if (movieWithDetails == null)
      {
        return null;
      }

      return movieWithDetails.ToDetailDtoFromMovie();
    }

    public async Task<bool> MovieExistsAsync(Guid id)
    {
      return await _context.Movie.AnyAsync(m => m.Id == id);
    }

    public async Task<MovieEntity?> UpdateMovieAsync(Guid id, MovieUpdateDto movieUpdateDto)
    {
      var movieFromDb = await _context.Movie.FirstOrDefaultAsync(a => a.Id == id);

      if (movieFromDb == null)
      {
        return null;
      }

      movieFromDb.Title = movieUpdateDto.Title;
      movieFromDb.Year = movieUpdateDto.Year;
      movieFromDb.Duration = movieUpdateDto.Duration;

      await _context.SaveChangesAsync();

      return movieFromDb;
    }
  }
}