using System.ComponentModel.DataAnnotations;

namespace MovieApi.Core.DTOs
{
    public class ActorCreateDto
    {
        [Required]
        public string Name {get;set;} = string.Empty;
        [Required]
        public string BirthYear {get;set;} = string.Empty;
    }
}