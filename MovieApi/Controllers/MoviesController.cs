using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.DTOs;
using MovieApi.Mappers;
using MovieApi.Models;

namespace MovieApi.Controllers
{
    [Route("api/movies")]
    [ApiController]
    public class MoviesController(MovieApiDbContext context) : ControllerBase
    {
        private readonly MovieApiDbContext _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovie()
        {
            return await _context.Movie.Select(m => m.ToDtoFromMovie()).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetMovie(Guid id)
        {
            var movie = await _context.Movie.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            return movie;
        }

        [HttpGet("{id}/details")]
        public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(Guid id)
        {
            var movie = await _context.Movie
                    .Include(r => r.Reviews)
                    .Include(a => a.Actors)
                    .Include(g => g.Genres)
                    .Include(r => r.Reviews)
                    .Include(m => m.MovieDetails)
                    .Where(m => m.Id == id)
                    .FirstOrDefaultAsync();

            if (movie == null)
            {
                return NotFound();
            }
            
            return movie.ToDetailDtoFromMovie();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(Guid id, MovieUpdateDto movie)
        {
            var movieFromDb = await _context.Movie.FirstOrDefaultAsync(a => a.Id == id);

            if (movieFromDb == null)
            {
                return NotFound();
            }

            movieFromDb.Title = movie.Title;
            movieFromDb.Year = movie.Year;
            movieFromDb.Duration = movie.Duration;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Movie>> PostMovie(MovieCreateDto movie)
        {
            var movieToSave = movie.ToMovieFromCreateDto();
            foreach (var actorId in movie.ActorIds)
            {
                var actor = await _context.Actors.Where(a => a.Id == Guid.Parse(actorId)).FirstOrDefaultAsync();
                if (actor == null)
                {
                    return NotFound("Actor not found in databse, add the actor first!");
                }
                
                movieToSave.Actors.Add(actor);
            }

            foreach (var genreId in movie.GenreIds)
            {
                var genre = await _context.Genres.Where(g => g.Id == Guid.Parse(genreId)).FirstOrDefaultAsync();

                if (genre == null)
                {
                    return NotFound("Genre not found in database, add the genre first!");
                }
                movieToSave.Genres.Add(genre);
            }
            await _context.MovieDetails.AddAsync(movieToSave.MovieDetails);
            await _context.Movie.AddAsync(movieToSave);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMovie", new { id = movieToSave.Id }, movie);
        } 
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(Guid id)
        {
            var movie = await _context.Movie.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            _context.Movie.Remove(movie);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MovieExists(Guid id)
        {
            return _context.Movie.Any(e => e.Id == id);
        }
    }
}
