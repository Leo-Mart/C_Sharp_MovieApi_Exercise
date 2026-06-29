using MovieApi.Core.DomainContracts;
using MovieApi.Core.Interfaces;
using MovieApi.Data.Context;

namespace MovieApi.Data.Repositories
{
    public class UnitOfWork(IMovieApiDbContext context, IMovieRepository movieRepo, IActorRepository actorRepo, IReviewRepository reviewRepo, IGenreRepository genreRepo) : IUnitOfWork
    {
        private readonly IMovieApiDbContext _context = context;
        private readonly IMovieRepository _movieRepo = movieRepo;
        private readonly IActorRepository _actorRepo = actorRepo;
        private readonly IReviewRepository _reviewRepo = reviewRepo;
        public readonly IGenreRepository _genreRepo = genreRepo;

        public IMovieRepository Movies => _movieRepo;

        public IReviewRepository Reviews => _reviewRepo;

        public IActorRepository Actors => _actorRepo;
        public IGenreRepository Genres => _genreRepo;


        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}