using System.ComponentModel.DataAnnotations;
using MovieApi.Models;

namespace MovieApi.DTOs
{
    public class MovieCreateDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Year { get; set; } = string.Empty;
        [Required]
        public int Duration { get; set; }
      
        public List<string> GenreIds { get; set; } = new List<string>();
      
        public List<string> ActorIds { get; set; } = new List<string>();
        public MovieDetailCreateDto MovieDetails { get; set; } = null!;

    }
}