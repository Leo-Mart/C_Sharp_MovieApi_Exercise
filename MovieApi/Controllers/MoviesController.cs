using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.DTOs;
using MovieApi.Mappers;
using MovieApi.Models;
using MovieApi.Services;

namespace MovieApi.Controllers
{
    [Route("api/movies")]
    [ApiController]
    public class MoviesController(IMovieService service) : ControllerBase
    {
        private readonly IMovieService _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovie()
        {
            var movies = await _service.GetAllMovies();


            return Ok(movies);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetMovie(Guid id)
        {
            var movie = await _service.GetMovieByIdAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            return Ok(movie);
        }

        [HttpGet("{id}/details")]
        public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(Guid id)
        {
            var movie = await _service.GetMovieDetailsAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            
            return Ok(movie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(Guid id, MovieUpdateDto movie)
        {
            var _ = await _service.UpdateMovieAsync(id, movie);

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Movie>> PostMovie(MovieCreateDto movie)
        {
           var savedMovie = await _service.CreateNewMovieAsync(movie);

           if(savedMovie == null)
            {
                return NotFound();
            }

            return CreatedAtAction("GetMovie", new { id = savedMovie.Id }, movie);
        } 
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(Guid id)
        {
            var _ = await _service.DeleteMovieAsync(id);

            return NoContent();
        }
  }
}
