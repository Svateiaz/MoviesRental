namespace MoviesRental.Models
{
    public class Rating
    {
        public int Id { get; set; }
        public string RatingName { get; set; }
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
