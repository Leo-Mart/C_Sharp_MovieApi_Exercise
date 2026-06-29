using MovieApi.Core.DTOs;
using MovieApi.Core.Models;

namespace MovieApi.Core.Mappers
{
    public static class MovieDetailMappers
    {
        public static MovieDetails ToMoveDetailsFromMovieDetailsCreateDto(this MovieDetailCreateDto movieDetails)
        {
            return new MovieDetails
            {
                Synopsis = movieDetails.Synopsis,
                Language = movieDetails.Language,
                Budget = movieDetails.Budget,
                MovieId = movieDetails.MovieId
            };
        }
    }
}