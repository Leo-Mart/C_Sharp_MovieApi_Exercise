namespace MovieApi.DTOs
{
    public class MovieDetailCreateDto
    {
        public string Synopsis {get;set;} = string.Empty;
        public string Language {get;set;} = string.Empty;
        public int Budget {get;set;}
        public Guid MovieId {get;set;}
    }
}