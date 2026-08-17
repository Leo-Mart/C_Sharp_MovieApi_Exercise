using Microsoft.EntityFrameworkCore;
using MovieApi.Interfaces;
using MovieApi.Services;
using Newtonsoft.Json;
using Scalar.AspNetCore;
using Serilog;

namespace MovieApi;

public class Program
{
    public static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console()
            .CreateLogger();
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddDbContext<MovieApiDbContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("MovieApiDbContext")
                    ?? throw new InvalidOperationException(
                        "Connection string 'MovieApiDbContext' not found."
                    )
            )
        );

        builder.Host.UseSerilog();

        // Add services to the container.

        builder
            .Services.AddControllers()
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder
            .Services.AddApiVersioning()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
            })
            .AddMvc()
            .AddOpenApi();
        builder.Services.AddScoped<IMovieApiDbContext, MovieApiDbContext>();
        builder.Services.AddScoped<IMovieService, MovieService>();
        builder.Services.AddScoped<IGenreService, GenreService>();
        builder.Services.AddScoped<IReportsService, ReportsService>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi().WithDocumentPerVersion();
            app.MapScalarApiReference(options =>
            {
                var descriptions = app.DescribeApiVersions();

                for (var i = 0; i < descriptions.Count; i++)
                {
                    var description = descriptions[i];
                    var isDefault = i == descriptions.Count - 1;
                    options.AddDocument(
                        description.GroupName,
                        description.GroupName,
                        isDefault: isDefault
                    );
                }
            });
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
