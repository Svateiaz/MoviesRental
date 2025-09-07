namespace MoviesRental.Models
{
    public class Rental
    {
        public int Id { get; set; }

        public string UserId { get; set; }   
        public User User { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }

        public DateTime RentDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedDate { get; set; }

        public string Status { get; set; }
        public bool ShippingRequired { get; set; }
        public int AddressId { get; set; }
        public Address Address { get; set; }

        public decimal? RentalPrice { get; set; }

    }
}
