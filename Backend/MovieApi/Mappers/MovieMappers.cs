using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Mappers
{
    public static class MovieMappers
    {
        public static MovieDetailDto ToDetailDtoFromMovie(this Movie movie)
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
                Actors = movie.Actors,
            };
        }

        public static Movie ToMovieFromCreateDto(this MovieCreateDto movieCreate)
        {
            return new Movie
            {
                Title = movieCreate.Title,
                Year = movieCreate.Year,
                Duration = movieCreate.Duration,
                MovieDetails = movieCreate.MovieDetails.ToMoveDetailsFromMovieDetailsCreateDto(),
            };
        }

        public static MovieDto ToDtoFromMovie(this Movie movie)
        {
            return new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration,
            };
        }
    }
}
