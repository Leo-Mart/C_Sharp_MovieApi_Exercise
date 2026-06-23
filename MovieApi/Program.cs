
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using MovieApi.Interfaces;
using MovieApi.Services;

namespace MovieApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddDbContext<MovieApiDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("MovieApiDbContext") ?? throw new InvalidOperationException("Connection string 'MovieApiDbContext' not found.")));

        // Add services to the container.

        builder.Services.AddControllers().AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
        });
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddScoped<IMovieApiDbContext, MovieApiDbContext>();
        builder.Services.AddScoped<IMovieService, MovieService>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
