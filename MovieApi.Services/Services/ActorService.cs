using MovieApi.Contracts.Contracts;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs;
using MovieApi.Core.Exceptions;
using MovieApi.Core.Models;
using MovieApi.Data.Mappers;


namespace MovieApi.Services.Services
{
    public class ActorService(IUnitOfWork uow) : IActorService
    {
        private readonly IUnitOfWork _uow = uow;
        public async Task<Movie?> AddActorToMovie(Guid movieId, Guid actorId)
        {
            var movie = await _uow.Movies.GetMovieDetailsAsync(movieId);

            if (movie.Actors.Any(a => a.Id == actorId))
            {
                throw new RuleException("This actor already exists on this movie", 400);
            }

            if (movie == null)
            {
                return null;
            }

            var actor = await _uow.Actors.GetActorByIdAsync(actorId);

            if (actor == null)
            {
                return null;
            }

            await _uow.Actors.AddActorToMovieAsync(movie, actor);
            await _uow.CompleteAsync();

            return movie;
        }

        public async Task<Actor?> AddNewActor(ActorCreateDto actor)
        {
            var actorToSave = actor.FromCreateDtoToActor();
            var savedActor = await _uow.Actors.AddNewActorAsync(actorToSave);
            await _uow.CompleteAsync();

            return savedActor;
        }

        public async Task<Actor?> GetActorById(Guid id)
        {
            var actor = await _uow.Actors.GetActorByIdAsync(id);
            if (actor == null)
            {
                return null;
            }
            return actor;
        }

        public async Task<(IEnumerable<Actor>, IPaginationMetaData)> GetAllActors(int pageNumber, int pageSize)
        {
            var actors = await _uow.Actors.GetAllActorsAsync();

            var totalItemCount = actors.Count();
            var paginationMetaData = new PaginationMetaData(totalItemCount, pageSize, pageNumber);

            IEnumerable<Actor> collectionToReturn = actors.Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToList();

            return (collectionToReturn, paginationMetaData);
        }

        public async Task<Actor?> UpdateActor(Guid actorId, ActorCreateDto actorCreateDto)
        {
            var actorFromDb = await _uow.Actors.GetActorByIdAsync(actorId);
            if (actorFromDb == null)
            {
                return null;
            }

            var updateActor = await _uow.Actors.UpdateActorAsync(actorCreateDto, actorFromDb);
            await _uow.CompleteAsync();
            return updateActor;
        }
    }
}