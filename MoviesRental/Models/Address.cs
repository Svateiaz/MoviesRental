namespace MoviesRental.Models
{
    public class Address
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public User AppUser { get; set; }
        public string Street { get; set; }
        public string City { get; set; }   
        public string County { get; set; }
        public int ZipCode { get; set; }    
    }
}
