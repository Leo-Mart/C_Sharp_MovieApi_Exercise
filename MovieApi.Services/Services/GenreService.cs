using MovieApi.Contracts.Contracts;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Models;


namespace MovieApi.Services.Services
{
    public class GenreService(IUnitOfWork uow) : IGenreService
    {
        public readonly IUnitOfWork _uow = uow;
        public async Task<Genre?> GetGenreById(Guid id)
        {
            var genre = await _uow.Genres.GetGenreByIdAsync(id);
            if (genre == null)
            {
                return null;
            }

            return genre;
        }
    }
}