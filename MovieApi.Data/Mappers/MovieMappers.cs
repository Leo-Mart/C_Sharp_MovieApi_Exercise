using MovieApi.Core.DTOs;
using MovieApi.Core.Models;

namespace MovieApi.Data.Mappers
{
    public static class MovieMappers
    {
        public static MovieDetailDto ToDetailDtoFromMovie(this MovieEntity movie)
        {
            return new MovieDetailDto
            {
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration,
                Synopsis = movie.MovieDetails.Synopsis,
                Language = movie.MovieDetails.Language,
                Budget = movie.MovieDetails.Budget,
                Reviews = movie.Reviews,
                Actors = movie.Actors
            };
        }

        public static MovieEntity ToMovieFromCreateDto(this MovieCreateDto movieCreate)
        {
            return new MovieEntity
            {
                Title = movieCreate.Title,
                Year = movieCreate.Year,
                Duration = movieCreate.Duration,
                MovieDetails = movieCreate.MovieDetails.ToMoveDetailsFromMovieDetailsCreateDto()

            };
        }

        public static MovieDto ToDtoFromMovie(this MovieEntity movie)
        {
            return new MovieDto
            {
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration
            };
        }
    }
}