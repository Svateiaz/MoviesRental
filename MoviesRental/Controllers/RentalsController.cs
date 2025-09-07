using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesRental.Models;
using MovieRental.Data;
using MoviesRental.ViewModels;

namespace MoviesRental.Controllers
{
    public class RentalsController : Controller
    {
        private readonly MovieRentalDbContext _context;
        private readonly UserManager<User> _userManager;

        public RentalsController(MovieRentalDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = _userManager.GetUserId(User);

            var savedAddress = await _context.Addresses
                .FirstOrDefaultAsync(a => a.UserId == userId);

            var savedPayment = await _context.Payments
                .OrderByDescending(p => p.Id)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            var cartItems = await _context.Cart
                .Include(c => c.Movie)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            var model = new CheckoutViewModel
            {
                NumberOfDays = 3,
                Address = savedAddress ?? new Address(),
                Payment = savedPayment ?? new Payment(),
                RememberInfo = savedAddress != null || savedPayment != null,
                CartItems = cartItems
            };

            return View(model);
        }



        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            if (model.RememberInfo)
                model.Address.UserId = userId;

            _context.Addresses.Add(model.Address);
            await _context.SaveChangesAsync();

            var cartItems = await _context.Cart
                .Include(c => c.Movie)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            foreach (var item in cartItems)
            {
                var rental = new Rental
                {
                    UserId = userId,
                    MovieId = item.MovieId,
                    RentDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(model.NumberOfDays),
                    Status = "Rented",
                    ShippingRequired = true,
                    AddressId = model.Address.Id
                };
                _context.Rentals.Add(rental);

                if (item.Movie.AvailableCopies.HasValue && item.Movie.AvailableCopies > 0)
                    item.Movie.AvailableCopies--;

                var paymentEntry = new Payment
                {
                    Rental = rental,
                    Amount = item.Movie.PricePerDay * item.Quantity * model.NumberOfDays,
                    PaymentDate = DateTime.Now,
                    Status = "Paid",
                    CardNumber = model.Payment.CardNumber
                };

                if (model.RememberInfo)
                    paymentEntry.UserId = userId;

                _context.Payments.Add(paymentEntry);
            }

            _context.Cart.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyRentals", "Rentals");
        }

        [HttpGet]
        public async Task<IActionResult> MyRentals()
        {
            var userId = _userManager.GetUserId(User);

            var rentals = await _context.Rentals
                .Include(r => r.Movie)
                .Include(r => r.Address)
                .Where(r => r.UserId == userId) 
                .OrderByDescending(r => r.RentDate)
                .ToListAsync();

            return View(rentals);
        }
    }
}
