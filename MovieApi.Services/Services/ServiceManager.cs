using MovieApi.Contracts.Contracts;

namespace MovieApi.Services.Services
{
    public class ServiceManager(IMovieService movieService, IActorService actorService, IReviewService reviewService, IAuthService authService) : IServiceManager
    {
        public IAuthService AuthService => authService;
        public IActorService ActorService => actorService;

        public IReviewService ReviewService => reviewService;
        public IMovieService MovieService => movieService;
    }

}