using MovieApi.Core.DTOs;
using MovieApi.Core.Models;

namespace MovieApi.Core.DomainContracts
{
    public interface IActorRepository
    {
        Task<IEnumerable<Actor>> GetAllActorsAsync();
        Task<Actor?> GetActorByIdAsync(Guid id);
        Task<Actor?> AddNewActorAsync(ActorCreateDto actor);
        Task<MovieEntity?> AddActorToMovieAsync(Guid movieId, Guid actorId);
        Task<Actor?> UpdateActorAsync(Guid id, ActorCreateDto actor);
    }
}