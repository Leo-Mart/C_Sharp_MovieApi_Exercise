using MovieApi.Core.DomainContracts;
using MovieApi.Core.Models;
using MovieApi.Services.Contracts;

namespace MovieApi.Services.Services
{
    public class ReviewService(IUnitOfWork uow) : IReviewService
    {
        public readonly IUnitOfWork _uow = uow;
        public async Task<Review?> AddNewReview(Guid movieId, Review review)
        {
            var movie = await _uow.Movies.GetMovieByIdAsync(movieId);
            if (movie == null)
            {
                return null;
            }

            var savedReview = await _uow.Reviews.AddNewReviewAsync(review);
            if (savedReview == null)
            {
                return null;
            }
            movie.Reviews.Add(savedReview);
            await _uow.CompleteAsync();
            return savedReview;
        }

        public async Task<Review?> DeleteReviewById(Guid id)
        {
            var review = await _uow.Reviews.GetReviewByIdAsync(id);
            if (review == null)
            {
                return null;
            }

            var deletedReview = await _uow.Reviews.DeleteReviewById(review);
            await _uow.CompleteAsync();

            return deletedReview;
        }

        public async Task<Review?> FindReviewById(Guid id)
        {
            var review = await _uow.Reviews.GetReviewByIdAsync(id);
            if (review == null)
            {
                return null;
            }

            return review;
        }

        public Task<IEnumerable<Review>> GetReviewsForMovie(Guid movieId)
        {
            throw new NotImplementedException();
        }
    }
}