using MovieApi.Core.DTOs;
using MovieApi.Core.Models;

namespace MovieApi.Core.DomainContracts
{
    public interface IActorRepository
    {
        Task<IEnumerable<Actor>> GetAllActorsAsync();
        Task<Actor?> GetActorByIdAsync(Guid id);
        Task<Actor?> AddNewActorAsync(Actor actor);
        Task<Movie?> AddActorToMovieAsync(Movie movie, Actor actor);
        Task<Actor?> UpdateActorAsync(ActorCreateDto actorUpdateDto, Actor actorToUpdate);
    }
}