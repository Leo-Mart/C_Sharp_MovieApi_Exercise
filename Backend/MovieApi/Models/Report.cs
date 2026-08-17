namespace MovieApi.Models
{
    public class Report
    {
        public ICollection<ActorActivity> MostActiveActors { get; set; } =
            new List<ActorActivity>();
        public ICollection<MostReviews> MostReviewedMovies { get; set; } = new List<MostReviews>();
        public ICollection<AverageRating>? AverageRatings { get; set; } = new List<AverageRating>();
    }

    public class AverageRating
    {
        public string Title { get; set; } = string.Empty;
        public double Rating { get; set; }
    }

    public class MostReviews
    {
        public string Title { get; set; } = string.Empty;
        public int AmountOfReviews { get; set; }
    }

    public class ActorActivity
    {
        public string Name { get; set; } = string.Empty;
        public int MoviesActedIn { get; set; }
    }
}
