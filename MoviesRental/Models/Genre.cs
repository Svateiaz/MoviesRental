namespace MoviesRental.Models
{
    public class Genre
    {
        public int? Id { get; set; }
        public string? GenreName { get; set; }
        public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();

    }
}
