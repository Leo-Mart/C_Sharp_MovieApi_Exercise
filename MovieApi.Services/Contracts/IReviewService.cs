using MovieApi.Core.Models;

namespace MovieApi.Services.Contracts
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetReviewsForMovie(Guid movieId);
        Task<Review?> AddNewReview(Guid movieId, Review review);
        Task<Review?> FindReviewById(Guid id);
        Task<Review?> DeleteReviewById(Guid id);
    }
}