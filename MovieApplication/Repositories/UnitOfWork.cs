using MovieApplication.Data;
using MovieApplication.Repositories.Interfaces;

namespace MovieApplication.Repositories
{
    /// <summary>
    /// Unit of Work pour gérer les transactions et coordonner les repositories
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MovieApplicationContext _context;
        private readonly Dictionary<Type, object> _repositories;

        // Repositories spécifiques
        private IMovieRepository _movieRepository;
        private IGenreRepository _genreRepository;
        private ICustomerRepository _customerRepository;

        public UnitOfWork(MovieApplicationContext context)
        {
            _context = context;
            _repositories = new Dictionary<Type, object>();
        }

        public IMovieRepository Movies
        {
            get
            {
                if (_movieRepository == null)
                {
                    _movieRepository = new MovieRepository(_context);
                }
                return _movieRepository;
            }
        }

        public IGenreRepository Genres
        {
            get
            {
                if (_genreRepository == null)
                {
                    _genreRepository = new GenreRepository(_context);
                }
                return _genreRepository;
            }
        }

        public ICustomerRepository Customers
        {
            get
            {
                if (_customerRepository == null)
                {
                    _customerRepository = new CustomerRepository(_context);
                }
                return _customerRepository;
            }
        }

        public IGenericRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);

            if (!_repositories.ContainsKey(type))
            {
                _repositories[type] = new GenericRepository<T>(_context);
            }

            return (IGenericRepository<T>)_repositories[type];
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
