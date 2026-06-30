using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs;
using MovieApi.Core.Interfaces;
using MovieApi.Core.Models;

namespace MovieApi.Data.Repositories
{
    public class ActorRepository(IMovieApiDbContext context) : IActorRepository
    {
        private readonly IMovieApiDbContext _context = context;

        public async Task<Movie?> AddActorToMovieAsync(Movie movie, Actor actor)
        {           
            movie.Actors.Add(actor);
            return movie;
        }

        public async Task<Actor?> AddNewActorAsync(Actor actor)
        {            
            await _context.Actors.AddAsync(actor);
            return actor;
        }

        public async Task<Actor?> GetActorByIdAsync(Guid id)
        {
            var actor = await _context.Actors.FindAsync(id);
            return actor;
        }

        public async Task<IEnumerable<Actor>> GetAllActorsAsync()
        {
            return await _context.Actors.ToListAsync();
        }

        public async Task<Actor?> UpdateActorAsync(ActorCreateDto actorToUpdateFrom, Actor actortoUpdate)
        {   
            actortoUpdate.Name = actorToUpdateFrom.Name;
            actortoUpdate.BirthYear = actorToUpdateFrom.BirthYear;

            return actortoUpdate;
        }
    }
}