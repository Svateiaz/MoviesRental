namespace MoviesRental.Models
{
    public class Movie
    {
        public int Id { get; set; }          
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? PosterPath { get; set; }
        public string? TrailerPath { get; set; }
        public int? AvailableCopies {  get; set; }
        public decimal PricePerDay { get; set; }
        public int RatingId { get; set; }
        
        public Rating Rating { get; set; }

        public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();


    }
}
