using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MoviesRental.Models;

namespace MoviesRental.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieRentalDbContext _context;

        public MoviesController(MovieRentalDbContext context)
        {
            _context = context;
        }

        private async Task<List<Genre>> GetAllGenresAsync()
        {
            return await _context.Genres.ToListAsync();
        }

        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.MovieGenres)
                    .ThenInclude(mg => mg.Genre)
                .Include(m => m.Rating)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            ViewData["AllGenres"] = await GetAllGenresAsync();
            return View(movie);
        }



        public async Task<IActionResult> Index()
        {
            ViewData["AllGenres"] = await _context.Genres.ToListAsync();
            ViewData["AllRatings"] = await _context.Ratings.ToListAsync();

            var movies = await _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.Rating)
                .ToListAsync();

            return View("~/Views/Movies.cshtml", movies);
        }


        [HttpGet]
        public async Task<IActionResult> FilterMovies(string? search, List<int>? genreIds, List<int>? ratingIds)
        {
            var movies = _context.Movies
                .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
                .Include(m => m.Rating)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                movies = movies.Where(m => m.Title.ToLower().Contains(search.ToLower()));

            if (genreIds != null && genreIds.Any())
                movies = movies.Where(m => m.MovieGenres.Any(g => genreIds.Contains(g.GenreId ?? 0)));

            if (ratingIds != null && ratingIds.Any())
                movies = movies.Where(m => ratingIds.Contains(m.RatingId));

            var list = await movies.ToListAsync();
            return PartialView("_MoviesPartial", list);
        }


    }
}
