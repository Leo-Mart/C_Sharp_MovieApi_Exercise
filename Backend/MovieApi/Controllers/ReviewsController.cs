using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Models;

namespace MovieApi.Controllers
{
    [Route("api/reviews")]
    [ApiController]
    public class ReviewsController(MovieApiDbContext context) : ControllerBase
    {
        private readonly MovieApiDbContext _context = context;

        [HttpGet("/api/movies/{movieId}/reviews")]
        public async Task<IEnumerable<Review>> GetReviews(Guid movieId)
        {
            return await _context.Reviews.Where(r => r.MovieId == movieId).ToListAsync();
        }

        [HttpPost("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<Review>> PostReview(Guid movieId, Review review)
        {
            var movie = await _context.Movies.FindAsync(movieId);
            if (movie == null)
            {
                return NotFound("Could not find movie");
            }
            // review.MovieId = movie.Id;
            await _context.Reviews.AddAsync(review);
            movie.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return review;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(Guid id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound("Could not find review");
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
