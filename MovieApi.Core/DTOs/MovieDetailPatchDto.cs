namespace MovieApi.Core.DTOs
{
    public class MovieDetailPatchDto
    {
        public string Synopsis { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public int Budget { get; set; }
    }
}