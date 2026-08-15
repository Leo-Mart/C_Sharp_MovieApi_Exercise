using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Models;
using MovieApi.Services;

namespace MovieApi.Controllers
{
    [Route("api/genres")]
    [ApiController]
    [ApiVersion("1.0")]
    public class GenreController(IGenreService genreSerivce, ILogger<GenreController> logger)
        : ControllerBase
    {
        private readonly IGenreService _genreService = genreSerivce;
        private readonly ILogger<GenreController> _logger = logger;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Genre>>> GetAllGenres()
        {
            var genres = await _genreService.GetAllGenresAsync();

            return Ok(genres);
        }
    }
}
