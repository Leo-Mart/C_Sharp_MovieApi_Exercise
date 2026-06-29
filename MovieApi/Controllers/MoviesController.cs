using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs;
using MovieApi.Core.Models;
using MovieApi.Services.Contracts;

namespace MovieApi.Controllers
{
    [Route("api/movies")]
    [ApiController]
    [ApiVersion("1.0")]
    public class MoviesControllerv1(IServiceManager serviceManager, ILogger<MoviesControllerv1> logger) : ControllerBase
    {
        private readonly IServiceManager _serviceManager = serviceManager;
        private readonly ILogger _logger = logger;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies()
        {
            var movies = await _serviceManager.MovieService.GetAllMovies();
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

        [HttpPost]
        public async Task<ActionResult<Movie>> PostMovie(MovieCreateDto movie)
        {
            var savedMovie = await _serviceManager.MovieService.AddNewMovie(movie);

            if (savedMovie == null)
            {
                return NotFound();
            }

            return CreatedAtAction("GetMovie", new { id = savedMovie.Id }, movie);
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
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(string? searchQuery)
        {
            var collection = await _serviceManager.MovieService.GetAllMovies();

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
