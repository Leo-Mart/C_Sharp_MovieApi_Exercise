using MovieApi.Core.Models;

namespace MovieApi.Contracts.Contracts
{
    public interface IGenreService
    {
        Task<Genre?> GetGenreById(Guid id);
    }
}