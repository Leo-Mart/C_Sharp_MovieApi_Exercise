using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Core.Models;
using MovieApi.Services.Contracts;


namespace MovieApi.Controllers
{
    [Route("api/reviews")]
    [ApiController]
    public class ReviewsController(IServiceManager serviceManager, ILogger<MoviesControllerv1> logger) : ControllerBase
    {
        private readonly IServiceManager _serviceManager = serviceManager;
        private readonly ILogger _logger = logger;

        [HttpGet("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviews(Guid movieId, int pageNumber = 1, int pageSize = 10)
        {
            var (reviews, paginationMetaData) = await _serviceManager.ReviewService.GetReviewsForMovie(movieId, pageNumber, pageSize);
            Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(paginationMetaData));
            return Ok(reviews);
        }

        [HttpPost("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<Review>> PostReview(Guid movieId, Review review)
        {
            var savedReview = await _serviceManager.ReviewService.AddNewReview(movieId, review);
            if(savedReview == null)
            {
                return NotFound();
            }
            return Ok(review);
        } 

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(Guid id)
        {
            var deletedReview = await _serviceManager.ReviewService.DeleteReviewById(id);
            return NoContent();
        }
    }
}