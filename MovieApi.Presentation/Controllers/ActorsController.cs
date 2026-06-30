
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.DTOs;
using MovieApi.Core.Exceptions;
using MovieApi.Core.Models;
using MovieApi.Contracts.Contracts;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;

namespace MovieApi.Presentation.Controllers
{
    [Route("api/actors")]
    [ApiController]
    public class ActorsController(IServiceManager serviceManager, ILogger<MoviesControllerv1> logger) : ControllerBase
    {
        private readonly IServiceManager _serviceManager = serviceManager;
        private readonly ILogger _logger = logger;
        const int maxPageSize = 100;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Actor>>> GetActors([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (pageSize > maxPageSize)
            {
                pageSize = maxPageSize;
            }
            var (actors, paginationMetaData) = await _serviceManager.ActorService.GetAllActors(pageNumber, pageSize);
            Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(paginationMetaData));
            return Ok(actors);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Actor>> GetActor(Guid id)
        {
            var actor = await _serviceManager.ActorService.GetActorById(id);

            if (actor == null)
            {
                return NotFound();
            }

            return Ok(actor);
        }

        [HttpPost]
        public async Task<ActionResult<Actor>> PostActor(ActorCreateDto actor)
        {
            var savedActor = await _serviceManager.ActorService.AddNewActor(actor);

            if (savedActor == null)
            {
                return NotFound();
            }

            return CreatedAtAction("GetActor", new { id = savedActor.Id }, actor);
        }

        [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
        public async Task<ActionResult<Movie>> AddActorToMovie(Guid movieId, Guid actorId)
        {
            try
            {
                var updatedMovie = await _serviceManager.ActorService.AddActorToMovie(movieId, actorId);

                if (updatedMovie == null)
                {
                    return NotFound();
                }

                return Ok(updatedMovie);
            }
            catch (RuleException ex)
            {

                return BadRequest(ex.Message);
            }

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(Guid id, ActorCreateDto actor)
        {
            var updatedActor = await _serviceManager.ActorService.UpdateActor(id, actor);
            if (updatedActor == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}