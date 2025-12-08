using MovieApplication.Models;

namespace MovieApplication.Repositories.Interfaces
{
    /// <summary>
    /// Repository spécifique pour Movie avec méthodes personnalisées
    /// </summary>
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        // Méthodes spécifiques aux Movies
        Task<IEnumerable<Movie>> GetMoviesWithGenreAsync();
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(Guid genreId);
        Task<IEnumerable<Movie>> GetMoviesInStockAsync();
        Task<IEnumerable<Movie>> GetMoviesByDateAsync();
        Task<Movie> GetMovieWithDetailsAsync(int id);
    }
}
