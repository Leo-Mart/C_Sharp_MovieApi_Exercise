using MovieApi.Core.DomainContracts;
using MovieApi.Core.Interfaces;
using MovieApi.Data.Context;

namespace MovieApi.Data.Repositories
{
    public class UnitOfWork(IMovieApiDbContext context, IMovieRepository movieRepo, IActorRepository actorRepo, IReviewRepository reviewRepo) : IUnitOfWork
    {
        private readonly IMovieApiDbContext _context = context;
        private readonly IMovieRepository _movieRepo = movieRepo;
        private readonly IActorRepository _actorRepo = actorRepo;
        private readonly IReviewRepository _reviewRepo = reviewRepo;

        public IMovieRepository Movies => _movieRepo;

        public IReviewRepository Reviews => _reviewRepo;

        public IActorRepository Actors => _actorRepo;

        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}