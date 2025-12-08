using MovieApplication.Models;
using MovieApplication.Repositories.Interfaces;
using MovieApplication.Services.Interfaces;

namespace MovieApplication.Services
{
    /// <summary>
    /// Service Movie avec logique métier utilisant le repository pattern
    /// </summary>
    public class MovieServiceRepository : IMovieServiceRepository
    {
        private readonly IUnitOfWork _unitOfWork;

        public MovieServiceRepository(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #region CRUD Operations

        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _unitOfWork.Movies.GetAllAsync();
        }

        public async Task<Movie> GetMovieByIdAsync(int id)
        {
            return await _unitOfWork.Movies.GetByIdAsync(id);
        }

        public async Task<Movie> GetMovieWithDetailsAsync(int id)
        {
            return await _unitOfWork.Movies.GetMovieWithDetailsAsync(id);
        }

        public async Task<Movie> CreateMovieAsync(Movie movie)
        {
            await _unitOfWork.Movies.AddAsync(movie);
            await _unitOfWork.SaveChangesAsync();
            return movie;
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            _unitOfWork.Movies.Update(movie);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteMovieAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(id);
            if (movie != null)
            {
                _unitOfWork.Movies.Remove(movie);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        #endregion

        #region Business Logic Methods

        public async Task<IEnumerable<Movie>> GetMoviesWithGenreAsync()
        {
            return await _unitOfWork.Movies.GetMoviesWithGenreAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(Guid genreId)
        {
            return await _unitOfWork.Movies.GetMoviesByGenreAsync(genreId);
        }

        public async Task<IEnumerable<Movie>> GetMoviesInStockAsync()
        {
            return await _unitOfWork.Movies.GetMoviesInStockAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByDateAsync()
        {
            return await _unitOfWork.Movies.GetMoviesByDateAsync();
        }

        public async Task<bool> IsMovieAvailableAsync(int movieId)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(movieId);
            return movie != null && movie.Stock > 0;
        }

        public async Task<int> GetMovieCountAsync()
        {
            return await _unitOfWork.Movies.CountAsync();
        }

        #endregion
    }
}
