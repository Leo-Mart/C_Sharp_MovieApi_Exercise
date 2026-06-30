
using MovieApi.Core.Models;


namespace MovieApi.Contracts.Contracts
{
    public interface IReviewService
    {
        Task<(IEnumerable<Review>, IPaginationMetaData)> GetReviewsForMovie(Guid movieId, int pageNumber, int pageSize);
        Task<Review?> AddNewReview(Guid movieId, Review review);
        Task<Review?> FindReviewById(Guid id);
        Task<Review?> DeleteReviewById(Guid id);
    }
}