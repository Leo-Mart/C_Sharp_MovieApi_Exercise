using MovieApi.Core.Models;

namespace MovieApi.Services.Contracts
{
    public interface IGenreService
    {
        Task<Genre?> GetGenreById(Guid id);
    }
}