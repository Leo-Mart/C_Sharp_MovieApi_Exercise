using MovieApi.Core.Models;

namespace MovieApi.Core.DomainContracts
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetReviewsForMovieAsync(Guid movieId);
        Task<Review?> AddNewReviewAsync(Guid movieId, Review review);
        Task<Review?> DeleteReviewById(Guid id);
    }
}