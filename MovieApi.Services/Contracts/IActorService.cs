using MovieApi.Core.DTOs;
using MovieApi.Core.Models;
using MovieApi.Services.Services;

namespace MovieApi.Services.Contracts
{
    public interface IActorService
    {
        Task<(IEnumerable<Actor>, PaginationMetaData)> GetAllActors(int pageNumber, int pageSize);
        Task<Actor?> GetActorById(Guid id);
        Task<Actor?> AddNewActor(ActorCreateDto actor);
        Task<Movie?> AddActorToMovie(Guid movieId, Guid actorId);
        Task<Actor?> UpdateActor(Guid actorId, ActorCreateDto actorCreateDto);

    }
}