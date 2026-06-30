using MovieApi.Core.DomainContracts;
using MovieApi.Core.Interfaces;
using MovieApi.Data.Context;

namespace MovieApi.Data.Repositories
{
    public class UnitOfWork(IMovieApiDbContext context, IMovieRepository movieRepo, IActorRepository actorRepo, IReviewRepository reviewRepo, IGenreRepository genreRepo, IUserRepository userRepo) : IUnitOfWork
    {
        private readonly IMovieApiDbContext _context = context;
        private readonly IMovieRepository _movieRepo = movieRepo;
        private readonly IActorRepository _actorRepo = actorRepo;
        private readonly IReviewRepository _reviewRepo = reviewRepo;
        private readonly IGenreRepository _genreRepo = genreRepo;
        private readonly IUserRepository _userRepo = userRepo;

        public IMovieRepository Movies => _movieRepo;

        public IReviewRepository Reviews => _reviewRepo;

        public IActorRepository Actors => _actorRepo;
        public IGenreRepository Genres => _genreRepo;
        public IUserRepository Users => _userRepo;


        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}