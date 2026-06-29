using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Interfaces;
using MovieApi.Core.Models;

namespace MovieApi.Data.Repositories
{
    public class ReviewRepository(IMovieApiDbContext context) : IReviewRepository
    {
        private readonly IMovieApiDbContext _context = context;

        public async Task<Review?> AddNewReviewAsync(Guid movieId, Review review)
        {
            var movie = await _context.Movie.FindAsync(movieId);
            if (movie == null)
            {
                return null;
            }
            await _context.Reviews.AddAsync(review);
            movie.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return review;
        }

        public async Task<Review?> DeleteReviewById(Guid id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return null;
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return review;
        }

        public async Task<IEnumerable<Review>> GetReviewsForMovieAsync(Guid movieId)
        {
            return await _context.Reviews.Where(r => r.MovieId == movieId).ToListAsync();
        }
    }
}