namespace MoviesRental.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public User AppUser { get; set; }

        public int MovieId { get; set; }
        public Movie Movie { get; set; }

        public int Quantity { get; set; } = 1;
    }
}
