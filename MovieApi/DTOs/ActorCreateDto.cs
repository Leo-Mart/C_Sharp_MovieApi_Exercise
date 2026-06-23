using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs
{
    public class ActorCreateDto
    {
        [Required]
        public string Name {get;set;} = string.Empty;
        [Required]
        public string BirthYear {get;set;} = string.Empty;
    }
}