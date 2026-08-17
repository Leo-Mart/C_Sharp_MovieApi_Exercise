using Microsoft.EntityFrameworkCore;
using MovieApi.Models;

namespace MovieApi.Services
{
    public class ReportsService(MovieApiDbContext context, ILogger<ReportsService> logger)
        : IReportsService
    {
        private readonly MovieApiDbContext _context = context;
        private readonly ILogger<ReportsService> _logger = logger;

        public async Task<List<AverageRating>> GetAverageRatingsAsync()
        {
            var ratings = new List<AverageRating>();

            var movies = await _context.Movies.Include(m => m.Reviews).ToListAsync();

            foreach (Movie m in movies)
            {
                var newRating = new AverageRating();

                newRating.Title = m.Title;
                var sum = 0;
                foreach (Review r in m.Reviews)
                {
                    if (r == null)
                    {
                        continue;
                    }
                    sum += r.Rating;
                }

                if (m.Reviews.Count == 0)
                {
                    newRating.Rating = 0;
                }
                else
                {
                    newRating.Rating = sum / m.Reviews.Count;
                }

                ratings.Add(newRating);
            }

            return ratings;
        }

        public async Task<List<ActorActivity>> GetMostActiveActorsAsync()
        {
            var actors = await _context.Actors.Include(a => a.Movies).ToListAsync();

            List<ActorActivity> actorActivity = actors
                .Select(a => new ActorActivity { Name = a.Name, MoviesActedIn = a.Movies.Count })
                .ToList();

            return actorActivity;
        }

        public async Task<List<MostReviews>> GetMostReviewdMoviesAsync()
        {
            var movies = await _context.Movies.Include(m => m.Reviews).ToListAsync();

            List<MostReviews> mostReviewedMovies = movies
                .Select(m => new MostReviews { Title = m.Title, AmountOfReviews = m.Reviews.Count })
                .ToList();

            return mostReviewedMovies;
        }
    }
}
