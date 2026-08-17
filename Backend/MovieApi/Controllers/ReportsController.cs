using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Models;
using MovieApi.Services;

namespace MovieApi.Controllers
{
    [Route("api/reports")]
    [ApiController]
    [ApiVersion("1.0")]
    public class ReportsController(IReportsService reportsSerice, ILogger<ReportsController> logger)
        : ControllerBase
    {
        private readonly IReportsService _reportsService = reportsSerice;
        private readonly ILogger<ReportsController> _logger = logger;

        [HttpGet]
        public async Task<ActionResult<Report>> GetReport()
        {
            var averageRatings = await _reportsService.GetAverageRatingsAsync();
            var mostActiveActors = await _reportsService.GetMostActiveActorsAsync();
            var mostReviewedMovies = await _reportsService.GetMostReviewdMoviesAsync();

            return Ok(
                new Report
                {
                    AverageRatings = averageRatings,
                    MostActiveActors = mostActiveActors,
                    MostReviewedMovies = mostReviewedMovies,
                }
            );
        }
    }
}
