using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieApi.Core.Interfaces;
using MovieApi.Data.Context;


namespace Movie.Data;

public static class DataServiceRegistration
{
  public static IServiceCollection AddDataServices(this IServiceCollection serviceCollection, string connString)
    {
        serviceCollection.AddDbContext<MovieApiDbContext>(options =>
                options.UseSqlServer(connString ?? throw new InvalidOperationException("Connection string 'MovieApiDbContext' not found.")));

        serviceCollection.AddScoped<IMovieApiDbContext, MovieApiDbContext>();

        return serviceCollection;
    }

}




