using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesRental.Models;
using MovieRental.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly MovieRentalDbContext _context;

    public AdminController(MovieRentalDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> MoviesOverview()
    {
        var movies = await _context.Movies.Include(m => m.MovieGenres).ToListAsync();
        var overview = BuildMoviesOverview(movies);
        return View(overview);
    }

    [HttpGet]
    public async Task<IActionResult> FilterMovies(string? movieId, string? title)
    {
        var movies = _context.Movies.Include(m => m.MovieGenres).AsQueryable();

        if (!string.IsNullOrEmpty(movieId) && int.TryParse(movieId, out var id))
            movies = movies.Where(m => m.Id == id);

        if (!string.IsNullOrEmpty(title))
            movies = movies.Where(m => m.Title.ToLower().Contains(title.ToLower()));

        var list = await movies.ToListAsync();
        var overview = BuildMoviesOverview(list);

        return PartialView("_MoviesTablePartial", overview);
    }

    private List<object> BuildMoviesOverview(List<Movie> movies)
    {
        return movies.Select(m => new
        {
            m.Id,
            m.Title,
            TotalCopies = m.AvailableCopies + _context.Rentals.Count(r => r.MovieId == m.Id && r.Status == "Rented"),
            AvailableCopies = m.AvailableCopies,
            RentedCopies = _context.Rentals.Count(r => r.MovieId == m.Id && r.Status == "Rented")
        }).ToList<object>();
    }



    [HttpGet]
    public async Task<IActionResult> AddMovie()
    {
        ViewData["AllGenres"] = await _context.Genres.ToListAsync();
        ViewData["AllRatings"] = await _context.Ratings.ToListAsync();
        return View(new Movie());
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMovie(Movie movie, List<int> selectedGenres, IFormFile posterFile, IFormFile trailerFile)
    {
        if (string.IsNullOrWhiteSpace(movie.Title) ||
            string.IsNullOrWhiteSpace(movie.Description) ||
            movie.ReleaseDate == default ||
            movie.AvailableCopies <= 0 ||
            movie.PricePerDay <= 0 ||
            movie.RatingId == 0 ||
            posterFile == null ||
            trailerFile == null ||
            selectedGenres == null || !selectedGenres.Any())
        {
            TempData["ToastMessage"] = "Please fill in all required fields.";
            TempData["ToastType"] = "danger";

            ViewData["AllGenres"] = await _context.Genres.ToListAsync();
            ViewData["AllRatings"] = await _context.Ratings.ToListAsync();

            return View(movie);
        }

        try
        {
            if (posterFile != null && posterFile.Length > 0)
            {
                var posterPath = Path.Combine("wwwroot/uploads/posters", posterFile.FileName);
                using (var stream = new FileStream(posterPath, FileMode.Create))
                {
                    await posterFile.CopyToAsync(stream);
                }
                movie.PosterPath = "/uploads/posters/" + posterFile.FileName;
            }

            if (trailerFile != null && trailerFile.Length > 0)
            {
                var trailerPath = Path.Combine("wwwroot/uploads/trailers", trailerFile.FileName);
                using (var stream = new FileStream(trailerPath, FileMode.Create))
                {
                    await trailerFile.CopyToAsync(stream);
                }
                movie.TrailerPath = "/uploads/trailers/" + trailerFile.FileName;
            }

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            foreach (var genreId in selectedGenres)
            {
                _context.MovieGenres.Add(new MovieGenre
                {
                    MovieId = movie.Id,
                    GenreId = genreId
                });
            }

            await _context.SaveChangesAsync();

            TempData["ToastMessage"] = "Movie added successfully";
            TempData["ToastType"] = "success";
            return RedirectToAction("MoviesOverview");
        }
        catch (Exception ex)
        {
            TempData["ToastMessage"] = "An error occurred while adding the movie: " + ex.Message;
            TempData["ToastType"] = "danger";

            ViewData["AllGenres"] = await _context.Genres.ToListAsync();
            ViewData["AllRatings"] = await _context.Ratings.ToListAsync();
            return View(movie);
        }
    }




    [HttpGet]
    public async Task<IActionResult> EditMovie(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.MovieGenres)
            .Include(m => m.Rating)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();

        ViewData["AllGenres"] = await _context.Genres.ToListAsync();
        ViewData["AllRatings"] = await _context.Ratings.ToListAsync(); 

        return View(movie);
    }

    [HttpPost]
    public async Task<IActionResult> EditMovie(Movie movie, List<int> selectedGenres, IFormFile posterFile, IFormFile trailerFile)
    {
        var movieInDb = await _context.Movies
            .Include(m => m.MovieGenres)
            .FirstOrDefaultAsync(m => m.Id == movie.Id);

        if (movieInDb == null) return NotFound();

        movieInDb.Title = movie.Title;
        movieInDb.Description = movie.Description;
        movieInDb.ReleaseDate = movie.ReleaseDate;
        movieInDb.AvailableCopies = movie.AvailableCopies;
        movieInDb.PricePerDay = movie.PricePerDay;

        movieInDb.RatingId = movie.RatingId;

        if (posterFile != null && posterFile.Length > 0)
        {
            var posterPath = Path.Combine("wwwroot/uploads/posters", posterFile.FileName);
            using (var stream = new FileStream(posterPath, FileMode.Create))
            {
                await posterFile.CopyToAsync(stream);
            }
            movieInDb.PosterPath = "/uploads/posters/" + posterFile.FileName;
        }

        if (trailerFile != null && trailerFile.Length > 0)
        {
            var trailerPath = Path.Combine("wwwroot/uploads/trailers", trailerFile.FileName);
            using (var stream = new FileStream(trailerPath, FileMode.Create))
            {
                await trailerFile.CopyToAsync(stream);
            }
            movieInDb.TrailerPath = "/uploads/trailers/" + trailerFile.FileName;
        }

        var oldGenres = _context.MovieGenres.Where(mg => mg.MovieId == movie.Id);
        _context.MovieGenres.RemoveRange(oldGenres);

        if (selectedGenres != null)
        {
            foreach (var genreId in selectedGenres)
            {
                _context.MovieGenres.Add(new MovieGenre
                {
                    MovieId = movie.Id,
                    GenreId = genreId
                });
            }
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("MoviesOverview");
    }



    [HttpPost]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();

        var movieGenres = _context.MovieGenres.Where(mg => mg.MovieId == movie.Id);
        _context.MovieGenres.RemoveRange(movieGenres);

        var rentals = _context.Rentals.Where(r => r.MovieId == id);
        _context.Rentals.RemoveRange(rentals);

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction("MoviesOverview");
    }

    public async Task<IActionResult> RentsOverview(string? rentalId, string? movieTitle, string? userName)
    {
        var rents = GetFilteredRents(rentalId, movieTitle, userName);
        var model = await rents.OrderByDescending(r => r.RentDate).ToListAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> FilterRents(string? rentalId, string? movieTitle, string? userName)
    {
        var rents = GetFilteredRents(rentalId, movieTitle, userName);
        var model = await rents.OrderByDescending(r => r.RentDate).ToListAsync();
        return PartialView("_RentsTablePartial", model);
    }

    private IQueryable<Rental> GetFilteredRents(string? rentalId, string? movieTitle, string? userName)
    {
        var rents = _context.Rentals
            .Include(r => r.Movie)
            .Include(r => r.User)
            .Include(r => r.Address)
            .AsQueryable();

        if (!string.IsNullOrEmpty(rentalId) && int.TryParse(rentalId, out var id))
            rents = rents.Where(r => r.Id == id);

        if (!string.IsNullOrEmpty(movieTitle))
            rents = rents.Where(r => r.Movie.Title.ToLower().Contains(movieTitle.ToLower()));

        if (!string.IsNullOrEmpty(userName))
            rents = rents.Where(r => r.User.UserName!.ToLower().Contains(userName.ToLower()));

        return rents;
    }

    [HttpGet]
    public async Task<IActionResult> EditRental(int id)
    {
        var rental = await _context.Rentals
            .Include(r => r.Movie)
            .Include(r => r.Address)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (rental == null) return NotFound();
        return View(rental);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRental(Rental rental)
    {
        var rentalInDb = await _context.Rentals
            .Include(r => r.Address)
            .FirstOrDefaultAsync(r => r.Id == rental.Id);

        if (rentalInDb == null) return NotFound();

        rentalInDb.UserId = rental.UserId;
        rentalInDb.MovieId = rental.MovieId;
        rentalInDb.RentDate = rental.RentDate;
        rentalInDb.DueDate = rental.DueDate;
        rentalInDb.Status = rental.Status;

        if (rental.Status == "Returned")
        {
            rentalInDb.ReturnedDate = rental.ReturnedDate ?? DateTime.Now;

            var days = (rentalInDb.ReturnedDate.Value - rentalInDb.RentDate).Days;
            if (days < 1) days = 1;
            var movie = await _context.Movies.FindAsync(rentalInDb.MovieId);
            rentalInDb.RentalPrice = movie != null ? movie.PricePerDay * days : 0;
        }
        else
        {
            rentalInDb.ReturnedDate = null;
            rentalInDb.RentalPrice = null;
        }


        if (rental.Address != null)
        {
            rentalInDb.Address.Street = rental.Address.Street;
            rentalInDb.Address.City = rental.Address.City;
            rentalInDb.Address.County = rental.Address.County;
            rentalInDb.Address.ZipCode = rental.Address.ZipCode;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("RentsOverview");
    }



    [HttpPost]
    public async Task<IActionResult> DeleteRental(int id)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental == null) return NotFound();

        var payments = _context.Payments.Where(p => p.RentalId == rental.Id);
        _context.Payments.RemoveRange(payments);

        _context.Rentals.Remove(rental);
        await _context.SaveChangesAsync();
        return RedirectToAction("RentsOverview");
    }
    [HttpPost]
    public async Task<IActionResult> MarkAsReturned(int rentalId)
    {
        var rental = await _context.Rentals
            .Include(r => r.Movie)
            .FirstOrDefaultAsync(r => r.Id == rentalId);

        if (rental == null)
            return NotFound();

        var now = DateTime.Now;
        rental.ReturnedDate = now;
        rental.Status = "Returned";

        int totalDays = (int)Math.Ceiling((now - rental.RentDate).TotalDays);
        totalDays = totalDays > 0 ? totalDays : 1; 

        decimal basePrice = rental.Movie.PricePerDay * totalDays;

        int overdueDays = (int)Math.Ceiling((now - rental.DueDate).TotalDays);
        decimal lateFee = 0;
        if (overdueDays > 0)
            lateFee = basePrice * 0.05m * overdueDays; 

        decimal totalPrice = basePrice + lateFee;

        if (totalDays == 1 && overdueDays <= 0)
        {
            totalPrice *= 0.5m;
        }

        rental.RentalPrice = totalPrice;


        if (rental.Movie.AvailableCopies.HasValue)
            rental.Movie.AvailableCopies++;

        await _context.SaveChangesAsync();

        return RedirectToAction("RentsOverview");
    }



}
