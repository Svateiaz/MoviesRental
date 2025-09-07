using Microsoft.AspNetCore.Mvc;
using MovieRental.Data;
using Microsoft.EntityFrameworkCore;

namespace MoviesRental.Controllers
{
    public class UsersController : Controller
    {
        private readonly MovieRentalDbContext _context;

        public UsersController(MovieRentalDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }
    }
}
