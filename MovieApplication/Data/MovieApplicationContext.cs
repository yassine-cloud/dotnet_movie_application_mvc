using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MovieApplication.Models;

namespace MovieApplication.Data
{
    public class MovieApplicationContext : DbContext
    {
        public MovieApplicationContext (DbContextOptions<MovieApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<MovieApplication.Models.Movie> Movie { get; set; } = default!;
        public DbSet<MovieApplication.Models.Genre> Genre { get; set; } = default!;
        public DbSet<MovieApplication.Models.Customer> Customer { get; set; } = default!;
    }
}
