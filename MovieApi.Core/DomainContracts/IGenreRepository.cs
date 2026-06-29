using MovieApi.Core.Models;

namespace MovieApi.Core.DomainContracts
{
    public interface IGenreRepository
    {
        Task<Genre?> GetGenreByIdAsync(Guid genreId);
    }
}