namespace MovieApplication.Repositories.Interfaces
{
    /// <summary>
    /// Interface pour gérer les transactions et coordonner les repositories
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        // Repositories spécifiques
        IMovieRepository Movies { get; }
        IGenreRepository Genres { get; }
        ICustomerRepository Customers { get; }

        // Méthodes de sauvegarde
        Task<int> SaveChangesAsync();
        int SaveChanges();

        // Méthode pour obtenir un repository générique
        IGenericRepository<T> Repository<T>() where T : class;
    }
}
