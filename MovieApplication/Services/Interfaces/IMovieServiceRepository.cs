using MovieApplication.Models;
using MovieApplication.Repositories.Interfaces;

namespace MovieApplication.Services.Interfaces
{
    /// <summary>
    /// Interface du service Movie avec logique métier
    /// </summary>
    public interface IMovieServiceRepository
    {
        // CRUD Operations
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task<Movie> GetMovieByIdAsync(int id);
        Task<Movie> GetMovieWithDetailsAsync(int id);
        Task<Movie> CreateMovieAsync(Movie movie);
        Task UpdateMovieAsync(Movie movie);
        Task DeleteMovieAsync(int id);

        // Business Logic Methods
        Task<IEnumerable<Movie>> GetMoviesWithGenreAsync();
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(Guid genreId);
        Task<IEnumerable<Movie>> GetMoviesInStockAsync();
        Task<IEnumerable<Movie>> GetMoviesByDateAsync();
        Task<bool> IsMovieAvailableAsync(int movieId);
        Task<int> GetMovieCountAsync();
    }
}
