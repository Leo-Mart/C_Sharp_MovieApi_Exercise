using Microsoft.Extensions.DependencyInjection;
using MovieApi.Contracts.Contracts;
using MovieApi.Services.Services;

namespace MovieApi.Services
{
    public static class ServicesRegistration
    {
        public static IServiceCollection AddServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IActorService, ActorService>();
            serviceCollection.AddScoped<IReviewService, ReviewService>();
            serviceCollection.AddScoped<IMovieService, MovieService>();
            serviceCollection.AddScoped<IGenreService, GenreService>();
            serviceCollection.AddScoped<IServiceManager, ServiceManager>();
            serviceCollection.AddScoped<ITokenService, TokenService>();
            serviceCollection.AddScoped<IAuthService, AuthService>();

            return serviceCollection;
        }
    }
}