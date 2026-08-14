using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Moq;
using MovieApi.Controllers;
using MovieApi.Models;
using MovieApi.Services;

namespace MovieApi.Tests
{
    public class MovieControllerTests(WebApplicationFactory<Program> app) : IClassFixture<WebApplicationFactory<Program>>
    {
        readonly HttpClient _client = app.CreateClient();


        [Fact]
        public async Task GetMovieById_ReturnsOK()
        {
            var response = await _client.GetAsync("/api/movies/0E6912AC-43E1-4890-A640-52B092F2AE4F");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task GetMovieById_ReturnsBadRequest()
        {
            var response = await _client.GetAsync("/api/movies/0E6912AC-43E1-4890-A640-52B092F2AE4X");

            Assert.Equal("BadRequest", response.StatusCode.ToString());
        }

        [Fact]
        public async Task GetById_ReturnsMovie()
        {
            var response = await _client.GetFromJsonAsync<Movie>("/api/movies/0E6912AC-43E1-4890-A640-52B092F2AE4F");


            Assert.NotNull(response);
            Assert.Equal("The Lord of the Rings: Fellowship of the Ring", response.Title);
        }

        [Fact]
        public async Task GetById_ReturnsOkWithMovie()
        {
            var mockService = new Mock<IMovieService>();
            mockService.Setup(s => s
                .GetMovieByIdAsync(Guid.Parse("e8a989ce-01cd-4b79-9994-514c46e46af7")))
                .ReturnsAsync(new Movie
                {
                    Id = Guid.Parse("e8a989ce-01cd-4b79-9994-514c46e46af7"),
                    Title = "The Lord of the Rings: Return of the King",
                    Year = "2003",
                    Duration = 180,
                });

            var controller = new MoviesController(mockService.Object);

            var result = await controller.GetMovie(Guid.Parse("e8a989ce-01cd-4b79-9994-514c46e46af7"));

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var movie = Assert.IsType<Movie>(okResult.Value);
            Assert.Equal("The Lord of the Rings: Return of the King", movie.Title);
        }
    }
}