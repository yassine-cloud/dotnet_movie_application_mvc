using System.Linq.Expressions;

namespace MovieApplication.Repositories.Interfaces
{
    /// <summary>
    /// Interface générique pour définir les opérations CRUD de base
    /// </summary>
    /// <typeparam name="T">Type de l'entité</typeparam>
    public interface IGenericRepository<T> where T : class
    {
        // Méthodes de lecture (Read)
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<T> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

        // Méthodes de création (Create)
        Task<T> AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);

        // Méthodes de mise à jour (Update)
        void Update(T entity);
        void UpdateRange(IEnumerable<T> entities);

        // Méthodes de suppression (Delete)
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);

        // Méthodes de comptage et existence
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

        // Méthodes avec navigation properties (Include)
        Task<IEnumerable<T>> GetAllWithIncludesAsync(params Expression<Func<T, object>>[] includes);
        Task<T> GetByIdWithIncludesAsync(int id, params Expression<Func<T, object>>[] includes);
        Task<T> GetByIdWithIncludesAsync(Guid id, params Expression<Func<T, object>>[] includes);
    }
}
