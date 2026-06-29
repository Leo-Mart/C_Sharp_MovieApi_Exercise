using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.Models;
using MovieApi.Services.Services;

namespace MovieApi.Services.Contracts
{
    public interface IReviewService
    {
        Task<(IEnumerable<Review>, PaginationMetaData)> GetReviewsForMovie(Guid movieId, int pageNumber, int pageSize);
        Task<Review?> AddNewReview(Guid movieId, Review review);
        Task<Review?> FindReviewById(Guid id);
        Task<Review?> DeleteReviewById(Guid id);
    }
}