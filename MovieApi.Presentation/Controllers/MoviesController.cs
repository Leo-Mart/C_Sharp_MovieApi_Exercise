using System.Text.Json;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MovieApi.Contracts.Contracts;
using MovieApi.Core.DTOs;
using MovieApi.Core.Exceptions;
using MovieApi.Core.Models;


namespace MovieApi.Presentation.Controllers
{
    [Route("api/movies")]
    [ApiController]
    [ApiVersion("1.0")]
    public class MoviesControllerv1(IServiceManager serviceManager, ILogger<MoviesControllerv1> logger) : ControllerBase
    {
        private readonly IServiceManager _serviceManager = serviceManager;
        private readonly ILogger _logger = logger;
        const int maxPageSize = 100;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (pageSize > maxPageSize)
            {
                pageSize = maxPageSize;
            }
            var (movies, paginationMetaData) = await _serviceManager.MovieService.GetAllMovies(pageNumber, pageSize);
            Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(paginationMetaData));
            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetMovie(Guid id)
        {
            var movie = await _serviceManager.MovieService.GetMovieById(id);

            if (movie == null)
            {
                _logger.LogInformation($"Movie with ID: {id} not found.");
                return NotFound();
            }

            return Ok(movie);
        }

        [HttpGet("{id}/details")]
        public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(Guid id)
        {
            var movie = await _serviceManager.MovieService.GetMovieWithDetails(id);
            if (movie == null)
            {
                return NotFound();
            }

            return Ok(movie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(Guid id, MovieUpdateDto movie)
        {
            var _ = await _serviceManager.MovieService.UpdateMovie(id, movie);

            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchMovie(Guid id, JsonPatchDocument<MoviePatchDto> moviePatch)
        {
            var updatedMovie = await _serviceManager.MovieService.PatchMovieAndDetails(id, moviePatch);
            if (updatedMovie == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Movie>> PostMovie(MovieCreateDto movie)
        {
            if (movie.GenreIds.Count == 0)
            {
                return BadRequest("A movie requires genres at creation.");
            }

            try
            {
                var savedMovie = await _serviceManager.MovieService.AddNewMovie(movie);

                if (savedMovie == null)
                {
                    return NotFound();
                }

                return CreatedAtAction("GetMovie", new { id = savedMovie.Id }, movie);
            }
            catch (RuleException ex)
            {

                return BadRequest(ex.Message);
            }



        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(Guid id)
        {
            var _ = await _serviceManager.MovieService.DeleteMovie(id);

            return NoContent();
        }
    }

    [Route("api/movies")]
    [ApiController]
    [ApiVersion("2.0")]
    public class MoviesControllerv2(IServiceManager serviceManager) : ControllerBase
    {
        private readonly IServiceManager _serviceManager = serviceManager;
        // <summary>
        // 
        // </summary>
        // <returns>All the movies currently in the database.</returns>
        // <response code="200">Returns the requested movies.</response>
        /// <summary>
        /// Retrives all the movies in the database
        /// </summary>
        /// <param name="searchQuery">Optionally lets user search for a title</param>
        /// <returns>A list of all the movies in the database, with only the movies that contain the passed in query, if passed in.</returns>
        /// <response code="200">Returns a list of all the movies in the database, with only the movies that contain the passed in query, if passed in.</response>
        /// <response code="404">If no movies where found, or now movies where found matching the search query</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(string? searchQuery, int pageNumber = 1, int pageSize = 10)
        {
            var (collection, paginationMetaData) = await _serviceManager.MovieService.GetAllMovies(pageNumber, pageSize);

            if (collection == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim();
                collection = collection.Where(m => m.Title.ToLower().Contains(searchQuery.ToLower()));
            }

            if (collection == null)
            {
                return NotFound();
            }

            return Ok(collection);
        }

    }
}
