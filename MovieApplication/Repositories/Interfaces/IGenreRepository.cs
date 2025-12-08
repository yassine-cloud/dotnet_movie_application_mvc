using MovieApplication.Models;

namespace MovieApplication.Repositories.Interfaces
{
    /// <summary>
    /// Repository spécifique pour Genre avec méthodes personnalisées
    /// </summary>
    public interface IGenreRepository : IGenericRepository<Genre>
    {
        // Méthodes spécifiques aux Genres
        Task<IEnumerable<Genre>> GetGenresWithMoviesAsync();
        Task<Genre> GetGenreWithMoviesAsync(Guid id);
        Task<IEnumerable<Genre>> GetTopGenresAsync(int count);
    }
}
