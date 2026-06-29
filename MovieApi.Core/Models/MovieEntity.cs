using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieApi.Core.Models
{
    public class MovieEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id {get;set;}
        public string Title {get;set;} = string.Empty;
        public string Year {get;set;} = string.Empty;
        public int Duration {get;set;} 
        public ICollection<Genre> Genres {get;set;} = new List<Genre>();
        public MovieDetails MovieDetails {get;set;} = null!;
        public ICollection<Review> Reviews {get;set;} = new List<Review>();
        public ICollection<Actor> Actors {get;set;} = new List<Actor>();

    }
}