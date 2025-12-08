using Microsoft.EntityFrameworkCore;
using MovieApplication.Data;
using MovieApplication.Models;
using MovieApplication.Repositories.Interfaces;

namespace MovieApplication.Repositories
{
    /// <summary>
    /// Implémentation du repository Movie avec méthodes spécifiques
    /// </summary>
    public class MovieRepository : GenericRepository<Movie>, IMovieRepository
    {
        private readonly MovieApplicationContext _context;

        public MovieRepository(MovieApplicationContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetMoviesWithGenreAsync()
        {
            return await _context.Movie
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(Guid genreId)
        {
            return await _context.Movie
                .Include(m => m.Genre)
                .Where(m => m.GenreId == genreId)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesInStockAsync()
        {
            return await _context.Movie
                .Include(m => m.Genre)
                .Where(m => m.Stock > 0)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByDateAsync()
        {
            return await _context.Movie
                .Include(m => m.Genre)
                .OrderByDescending(m => m.DateAjoutMovie)
                .ThenBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<Movie> GetMovieWithDetailsAsync(int id)
        {
            return await _context.Movie
                .Include(m => m.Genre)
                .Include(m => m.Customers)
                .FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
