using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs
{
    public class MovieUpdateDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Year { get; set; } = string.Empty;
        [Required]
        public int Duration { get; set; }
    }
}