using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Interfaces;
using MovieApi.Core.Models;

namespace MovieApi.Data.Repositories
{
    public class ReviewRepository(IMovieApiDbContext context) : IReviewRepository
    {
        private readonly IMovieApiDbContext _context = context;

        public async Task<Review?> AddNewReviewAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
            return review;
        }

        public async Task<Review?> DeleteReviewById(Review review)
        {
            _context.Reviews.Remove(review);
            return review;
        }

        public async Task<Review?> GetReviewByIdAsync(Guid id)
        {
            var review = await _context.Reviews.FindAsync(id);
            return review;
        }

        public async Task<IEnumerable<Review>> GetReviewsForMovieAsync(Guid movieId)
        {
            return await _context.Reviews.Where(r => r.MovieId == movieId).ToListAsync();
        }
    }
}