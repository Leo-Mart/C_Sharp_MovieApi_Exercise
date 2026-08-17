using MovieApi.Models;

namespace MovieApi.Services
{
    public interface IReportsService
    {
        Task<List<AverageRating>> GetAverageRatingsAsync();
        Task<List<ActorActivity>> GetMostActiveActorsAsync();
        Task<List<MostReviews>> GetMostReviewdMoviesAsync();
    }
}
