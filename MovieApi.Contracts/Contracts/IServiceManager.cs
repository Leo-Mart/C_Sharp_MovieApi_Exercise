
namespace MovieApi.Contracts.Contracts
{
    public interface IServiceManager
    {
        public IActorService ActorService { get; }
        public IReviewService ReviewService { get; }
        public IMovieService MovieService { get; }
        public IAuthService AuthService { get; }
    }
}