using Microsoft.EntityFrameworkCore;
using MovieApplication.Data;
using MovieApplication.Models;
using MovieApplication.Repositories.Interfaces;

namespace MovieApplication.Repositories
{
    /// <summary>
    /// Implémentation du repository Genre avec méthodes spécifiques
    /// </summary>
    public class GenreRepository : GenericRepository<Genre>, IGenreRepository
    {
        private readonly MovieApplicationContext _context;

        public GenreRepository(MovieApplicationContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Genre>> GetGenresWithMoviesAsync()
        {
            return await _context.Genre
                .Include(g => g.Movies)
                .OrderBy(g => g.Name)
                .ToListAsync();
        }

        public async Task<Genre> GetGenreWithMoviesAsync(Guid id)
        {
            return await _context.Genre
                .Include(g => g.Movies)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<IEnumerable<Genre>> GetTopGenresAsync(int count)
        {
            return await _context.Genre
                .Include(g => g.Movies)
                .OrderByDescending(g => g.Movies.Count)
                .Take(count)
                .ToListAsync();
        }
    }
}
