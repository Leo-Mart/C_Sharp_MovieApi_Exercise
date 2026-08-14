using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs
{
    public class ActorUpdateDto
    {
        [Required]
        public string Name {get;set;} = string.Empty;
        [Required]
        public string BirthYear {get;set;} = string.Empty;
    }
}