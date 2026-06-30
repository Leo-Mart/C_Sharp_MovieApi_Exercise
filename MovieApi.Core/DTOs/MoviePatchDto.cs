namespace MovieApi.Core.DTOs
{
    public class MoviePatchDto
    {
        public string Title { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
        public int Duration { get; set; }

        public MovieDetailPatchDto MovieDetails { get; set; } = null!;
    }
}