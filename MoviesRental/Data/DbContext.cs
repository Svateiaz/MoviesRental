using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MoviesRental.Models;

namespace MovieRental.Data
{
    public class MovieRentalDbContext : IdentityDbContext<User>
    {
        public MovieRentalDbContext(DbContextOptions<MovieRentalDbContext> options)
            : base(options) { }

        public DbSet<Genre> Genres { get; set; }
        public DbSet<Rating> Ratings { get; set; }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<MovieGenre> MovieGenres { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<Cart> Cart { get; set; }

        public DbSet<Payment> Payments { get; set; }
        public DbSet<Address> Addresses { get; set; }
    }
}
