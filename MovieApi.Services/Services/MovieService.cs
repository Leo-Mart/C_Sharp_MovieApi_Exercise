using Microsoft.AspNetCore.JsonPatch;
using MovieApi.Contracts.Contracts;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs;
using MovieApi.Core.Exceptions;
using MovieApi.Core.Models;
using MovieApi.Data.Mappers;

namespace MovieApi.Services.Services
{
  public class MovieService(IUnitOfWork uow) : IMovieService
  {
    public readonly IUnitOfWork _uow = uow;

    public async Task<Movie?> AddNewMovie(MovieCreateDto movie)
    {
      if (await _uow.Movies.MovieExistsByNameAsync(movie.Title))
      {
        throw new RuleException("A movie with that name already exists!", 400);
      }
      if(movie.MovieDetails.Budget < 0)
      {
        throw new RuleException("A movie cannot have a negative budget", 400);
      }
      var movieToSave = movie.ToMovieFromCreateDto();
      foreach (var actorId in movie.ActorIds)
      {
        var actor = await _uow.Actors.GetActorByIdAsync(Guid.Parse(actorId));
        if (actor == null)
        {
          return null;
        }

        movieToSave.Actors.Add(actor);
      }

      foreach (var genreId in movie.GenreIds)
      {
        var genre = await _uow.Genres.GetGenreByIdAsync(Guid.Parse(genreId));

        if (genre == null)
        {
          return null;
        }
        movieToSave.Genres.Add(genre);
      }

      if(movieToSave.Genres.Any(g => g.Name == "Documentary"))
      {
        if (movieToSave.Actors.Count > 10 && movieToSave.MovieDetails.Budget > 1000000)
        {
          throw new RuleException("Too much money and to many people!", 400);
        }
      }

      await _uow.Movies.AddNewMovieAsync(movieToSave);
      await _uow.CompleteAsync();

      return movieToSave;

    }

    public async Task<MovieDto?> DeleteMovie(Guid movieId)
    {
      var movie = await _uow.Movies.GetMovieByIdAsync(movieId);
      if (movie == null)
      {
        return null;
      }

      await _uow.Movies.DeleteMovieAsync(movie);
      await _uow.CompleteAsync();

      return movie.ToDtoFromMovie();
    }

    public async Task<bool> DoesMovieExist(Guid id)
    {
      return await _uow.Movies.MovieExistsAsync(id);
    }

    public async Task<(IEnumerable<MovieDto>, IPaginationMetaData)> GetAllMovies(int pageNumber, int pageSize)
    {
      var movies = await _uow.Movies.GetAllMoviesAsync();

      var totalItemCount = movies.Count();
      var paginationMetaData = new PaginationMetaData(totalItemCount, pageSize, pageNumber);

      IEnumerable<MovieDto> collectionToReturn = movies.Select(m => m.ToDtoFromMovie()).Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToList();
      return (collectionToReturn, paginationMetaData);
    }

    public async Task<MovieDto> GetMovieById(Guid movieId)
    {
      var movie = await _uow.Movies.GetMovieByIdAsync(movieId);

      if (movie == null)
      {
        return null;
      }

      return movie.ToDtoFromMovie();


    }

    public async Task<MovieDetailDto?> GetMovieWithDetails(Guid id)
    {
      var movieWithDetails = await _uow.Movies.GetMovieDetailsAsync(id);

      if (movieWithDetails == null)
      {
        return null;
      } 

      return movieWithDetails.ToDetailDtoFromMovie();
    }

    public async Task<MovieDetailDto?> PatchMovieAndDetails(Guid movieId, JsonPatchDocument<MoviePatchDto> moviePatch)
    {
      var movieFromDb = await _uow.Movies.GetMovieDetailsAsync(movieId);
      if (movieFromDb == null)
      {
        return null;
      }

      var movieToPatch = new MoviePatchDto()
      {
        Title = movieFromDb.Title,
        Year = movieFromDb.Year,
        Duration = movieFromDb.Duration,
        MovieDetails = new MovieDetailPatchDto()
        {
          Synopsis = movieFromDb.MovieDetails.Synopsis,
          Language = movieFromDb.MovieDetails.Language,
          Budget = movieFromDb.MovieDetails.Budget
        }
      };
      moviePatch.ApplyTo(movieToPatch);

      var patchedMovie = await _uow.Movies.PatchMovie(movieFromDb, movieToPatch);
      await _uow.CompleteAsync();
      return patchedMovie.ToDetailDtoFromMovie();

    }

    public async Task<MovieDto?> UpdateMovie(Guid movieId, MovieUpdateDto movieUpdateDto)
    {
      var movieFromDb = await _uow.Movies.GetMovieByIdAsync(movieId);

      if (movieFromDb == null)
      {
        return null;
      }

      var updatedMovie = await _uow.Movies.UpdateMovieAsync(movieFromDb, movieUpdateDto);
      await _uow.CompleteAsync();

      return updatedMovie.ToDtoFromMovie();
    }
  }
}