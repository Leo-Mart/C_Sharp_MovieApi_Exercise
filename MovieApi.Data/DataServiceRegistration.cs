using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Interfaces;
using MovieApi.Data.Context;
using MovieApi.Data.Repositories;


namespace MovieApi.Data;

public static class DataServiceRegistration
{
  public static IServiceCollection AddDataServices(this IServiceCollection serviceCollection, string connString)
    {
        serviceCollection.AddDbContext<MovieApiDbContext>(options =>
                options.UseSqlServer(connString ?? throw new InvalidOperationException("Connection string 'MovieApiDbContext' not found.")));

        serviceCollection.AddScoped<IMovieApiDbContext, MovieApiDbContext>();
        serviceCollection.AddScoped<IMovieRepository, MovieRepository>();
        serviceCollection.AddScoped<IActorRepository, ActorRepository>();
        serviceCollection.AddScoped<IReviewRepository, ReviewRepository>();
        serviceCollection.AddScoped<IGenreRepository, GenreRepository>();
        serviceCollection.AddScoped<IUserRepository, UserRepository>();
        serviceCollection.AddScoped<IUnitOfWork, UnitOfWork>();

        return serviceCollection;
    }

}




