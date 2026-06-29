using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace MovieApi.Core.Models
{
    public class MovieDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id {get;set;}
        public string Synopsis {get;set;} = string.Empty;
        public string Language {get;set;} = string.Empty;
        public int Budget {get;set;}
        public Guid MovieId {get;set;}
        public MovieEntity Movie {get;set;} = null!;
    }
}