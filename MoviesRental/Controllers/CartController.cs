using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesRental.Models;
using MovieRental.Data;

namespace MoviesRental.Controllers
{
    public class CartController : Controller
    {
        private readonly MovieRentalDbContext _context;
        private readonly UserManager<User> _userManager;

        public CartController(MovieRentalDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int movieId)
        {
            var userId = _userManager.GetUserId(User);
            var existingItem = await _context.Cart
                .FirstOrDefaultAsync(c => c.UserId == userId && c.MovieId == movieId);

            if (existingItem != null)
                existingItem.Quantity++;
            else
                _context.Cart.Add(new Cart { UserId = userId, MovieId = movieId, Quantity = 1 });

            await _context.SaveChangesAsync();

            var cartCount = await _context.Cart
                .Where(c => c.UserId == userId)
                .SumAsync(c => c.Quantity);

            return Json(new { success = true, cartCount });
        }


        [HttpPost]
        public async Task<IActionResult> UpdateCart(int CartId, int Quantity)
        {
            var userId = _userManager.GetUserId(User);
            var cartItem = await _context.Cart
                .FirstOrDefaultAsync(c => c.Id == CartId && c.UserId == userId);

            if (cartItem != null)
            {
                cartItem.Quantity = Quantity;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Cart");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartId)
        {
            var userId = _userManager.GetUserId(User);
            var cartItem = await _context.Cart
                .FirstOrDefaultAsync(c => c.Id == cartId && c.UserId == userId);

            if (cartItem != null)
            {
                _context.Cart.Remove(cartItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Cart");
        }

        public async Task<IActionResult> Cart()
        {
            var userId = _userManager.GetUserId(User);
            var cartItems = await _context.Cart
                .Include(c => c.Movie)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            return View(cartItems);
        }
    }
}
