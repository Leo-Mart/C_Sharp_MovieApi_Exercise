
using MovieApi.Models;

namespace MovieApi.DTOs
{
    public class MovieDetailDto
    {
        public string Title {get;set;} = string.Empty;
        public string Year {get;set;} = string.Empty;
        public int Duration {get;set;} 
        public string Synopsis {get;set;} = string.Empty;
        public string Language {get;set;} = string.Empty;
        public int Budget {get;set;}

        public ICollection<Review> Reviews {get;set;} = new List<Review>();
        public ICollection<Actor> Actors {get;set;} = new List<Actor>();
    }
}