using MovieApplication.Models;

namespace MovieApplication.Repositories.Interfaces
{
    /// <summary>
    /// Repository spécifique pour Customer avec méthodes personnalisées
    /// </summary>
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        // Méthodes spécifiques aux Customers
        Task<IEnumerable<Customer>> GetCustomersWithMembershipAsync();
        Task<Customer> GetCustomerWithDetailsAsync(int id);
        Task<IEnumerable<Customer>> GetSubscribedCustomersAsync();
        Task<IEnumerable<Customer>> GetCustomersByMembershipAsync(int membershipTypeId);
    }
}
