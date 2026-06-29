using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs;
using MovieApi.Core.Interfaces;
using MovieApi.Core.Models;
using MovieApi.Data.Mappers;

namespace MovieApi.Data.Repositories
{
    public class ActorRepository(IMovieApiDbContext context) : IActorRepository
    {
        private readonly IMovieApiDbContext _context = context;

        public async Task<MovieEntity?> AddActorToMovieAsync(Guid movieId, Guid actorId)
        {
            var movie = await _context.Movie.FindAsync(movieId);

            if (movie == null)
            {
                return null;
            }

            var actor = await _context.Actors.FindAsync(actorId);

            if (actor == null)
            {
                return null;
            }

            movie.Actors.Add(actor);
            await _context.SaveChangesAsync();

            return movie;
        }

        public async Task<Actor?> AddNewActorAsync(ActorCreateDto actor)
        {
            var actorToSave = actor.FromCreateDtoToActor();
            await _context.Actors.AddAsync(actorToSave);
            await _context.SaveChangesAsync();

            return actorToSave;
        }

        public async Task<Actor?> GetActorByIdAsync(Guid id)
        {
            var actor = await _context.Actors.FindAsync(id);

            if (actor == null)
            {
                return null;
            }

            return actor;
        }

        public async Task<IEnumerable<Actor>> GetAllActorsAsync()
        {
            return await _context.Actors.ToListAsync();
        }

        public async Task<Actor?> UpdateActorAsync(Guid id, ActorCreateDto actor)
        {
            var actorFromDb = await _context.Actors.FirstOrDefaultAsync(a => a.Id == id);

            if (actorFromDb == null)
            {
                return null;
            }

            actorFromDb.Name = actor.Name;
            actorFromDb.BirthYear = actor.BirthYear;

            await _context.SaveChangesAsync();

            return actorFromDb;
        }
    }
}