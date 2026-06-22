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
        public async Task<ActionResult<IEnumerable<Movie>>> GetMovie()
        {
            return await _context.Movie.ToListAsync();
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
            var movie = await _context.Movie.Include(r => r.Reviews).Include(a => a.Actors).Include(g => g.Genres).Include(r => r.Reviews).Include(m => m.MovieDetails).Where(m => m.Id == id).FirstOrDefaultAsync();

            if (movie == null)
            {
                return NotFound();
            }
            
            return movie.ToDetailDtoFromMovie();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(Guid id, Movie movie)
        {
            if (id != movie.Id)
            {
                return BadRequest();
            }

            _context.Entry(movie).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Movie>> PostMovie(MovieCreateDto movie)
        {
            var movieToSave = movie.ToMovieFromCreateDto();
            foreach (var actorId in movie.ActorIds)
            {
                Console.WriteLine("ACTORID: " + actorId);
                var actor = await _context.Actors.Where(a => a.Id == Guid.Parse(actorId)).FirstOrDefaultAsync();
                if (actor == null)
                {
                    return NotFound("Actor not found in databse, add the actor first!");
                }
                Console.WriteLine("ACTORNAME " + actor.Name);
                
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
            Console.WriteLine(movieToSave.Actors.Count);
            Console.WriteLine(movieToSave.Genres.Count);
            _context.MovieDetails.Add(movieToSave.MovieDetails);
            _context.Movie.Add(movieToSave);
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
