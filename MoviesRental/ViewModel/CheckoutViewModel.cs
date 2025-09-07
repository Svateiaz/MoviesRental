using MoviesRental.Models;

namespace MoviesRental.ViewModels
{
    public class CheckoutViewModel
    {
        public int NumberOfDays { get; set; }
        public Address Address { get; set; } = new Address();
        public Payment Payment { get; set; } = new Payment();
        public bool RememberInfo { get; set; }
        public List<Cart> CartItems { get; set; } = new List<Cart>();

    }
}
