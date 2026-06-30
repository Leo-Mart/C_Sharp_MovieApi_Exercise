using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs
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