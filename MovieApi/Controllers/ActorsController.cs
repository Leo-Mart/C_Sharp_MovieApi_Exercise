
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DTOs;
using MovieApi.Core.Models;
using MovieApi.Data.Context;
using MovieApi.Data.Mappers;

namespace MovieApi.Controllers
{
    [Route("api/actors")]
    [ApiController]
    public class ActorsController(MovieApiDbContext context) : ControllerBase
    {
        private readonly MovieApiDbContext _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Actor>>> GetActors()
        {
            return await _context.Actors.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Actor>> GetActor(Guid id)
        {
            var actor = await _context.Actors.FindAsync(id);

            if (actor == null)
            {
                return NotFound();
            }

            return actor;
        }

        [HttpPost]
        public async Task<ActionResult<Actor>> PostActor(ActorCreateDto actor)
        {
            var actorToSave = actor.FromCreateDtoToActor();
            await _context.Actors.AddAsync(actorToSave);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetActor", new { id = actorToSave.Id}, actor);
        }

        [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
        public async Task<ActionResult<MovieEntity>> AddActorToMovie(Guid movieId, Guid actorId)
        {
            var movie = await _context.Movie.FindAsync(movieId);

            if (movie == null)
            {
                return NotFound("Could not find movie");
            }

            var actor = await _context.Actors.FindAsync(actorId);

            if (actor == null)
            {
                return NotFound("Could not find actor");
            }

            movie.Actors.Add(actor);
            await _context.SaveChangesAsync();

            return movie;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(Guid id, ActorCreateDto actor)
        {
            var actorFromDb = await _context.Actors.FirstOrDefaultAsync(a => a.Id == id);

            if (actorFromDb == null)
            {
                return NotFound();
            }

            actorFromDb.Name = actor.Name;
            actorFromDb.BirthYear = actor.BirthYear;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ActorExists(Guid id)
        {
            return _context.Actors.Any(e => e.Id == id);
        }
    }
}