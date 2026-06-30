using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MovieApi.Contracts.Contracts;
using MovieApi.Core.Exceptions;
using MovieApi.Core.Models;



namespace MovieApi.Presentation.Controllers
{
    [Route("api/reviews")]
    [ApiController]
    public class ReviewsController(IServiceManager serviceManager, ILogger<MoviesControllerv1> logger) : ControllerBase
    {
        private readonly IServiceManager _serviceManager = serviceManager;
        private readonly ILogger _logger = logger;
        const int maxPageSize = 100;

        [HttpGet("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviews(Guid movieId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (pageSize > maxPageSize)
            {
                pageSize = maxPageSize;
            }
            var (reviews, paginationMetaData) = await _serviceManager.ReviewService.GetReviewsForMovie(movieId, pageNumber, pageSize);
            Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(paginationMetaData));
            return Ok(reviews);
        }

        [HttpPost("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<Review>> PostReview(Guid movieId, Review review)
        {
            try
            {
                var savedReview = await _serviceManager.ReviewService.AddNewReview(movieId, review);
                if (savedReview == null)
                {
                    return NotFound();
                }
                return Created();
            }
            catch (RuleException ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(Guid id)
        {
            var deletedReview = await _serviceManager.ReviewService.DeleteReviewById(id);
            return NoContent();
        }
    }
}