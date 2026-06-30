using MovieApi.Contracts.Contracts;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Exceptions;
using MovieApi.Core.Models;

namespace MovieApi.Services.Services
{
    public class ReviewService(IUnitOfWork uow) : IReviewService
    {
        public readonly IUnitOfWork _uow = uow;
        public async Task<Review?> AddNewReview(Guid movieId, Review review)
        {
            var reviewCount = await _uow.Reviews.CountNumberOfReviewsForMovieAsync(movieId);
            if (reviewCount >= 10)
            {
                throw new RuleException("A move cannot have more than 10 reviews.", 400);
            }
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

        public async Task<(IEnumerable<Review>, IPaginationMetaData)> GetReviewsForMovie(Guid movieId, int pageNumber, int pageSize)
        {
            var reviewsForMovie = await _uow.Reviews.GetReviewsForMovieAsync(movieId);

            var totalItemCount = reviewsForMovie.Count();
            var paginationMetaData = new PaginationMetaData(totalItemCount, pageSize, pageNumber);

            IEnumerable<Review> collectionToReturn = reviewsForMovie.Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToList();

            return (collectionToReturn, paginationMetaData);

        }
    }
}