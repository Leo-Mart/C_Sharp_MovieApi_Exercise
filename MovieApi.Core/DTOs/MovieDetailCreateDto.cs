using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs
{
    public class MovieDetailCreateDto
    {
        [Required]
        [MaxLength(500, ErrorMessage = "Synopsis has a max length of 500 characters.")]
        public string Synopsis {get;set;} = string.Empty;
        [Required]
        public string Language {get;set;} = string.Empty;
        [Required]
        public int Budget {get;set;}
        [Required]
        public Guid MovieId {get;set;}
    }
}