using MovieApi.Core.Models;

namespace MovieApi.Core.DomainContracts
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetReviewsForMovieAsync(Guid movieId);
        Task<Review?> AddNewReviewAsync(Review review);
        Task<Review?> GetReviewByIdAsync(Guid id);
        Task<Review?> DeleteReviewById(Review review);
    }
}