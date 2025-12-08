using Microsoft.EntityFrameworkCore;
using MovieApplication.Data;
using MovieApplication.Models;
using MovieApplication.Repositories.Interfaces;

namespace MovieApplication.Repositories
{
    /// <summary>
    /// Implémentation du repository Customer avec méthodes spécifiques
    /// </summary>
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        private readonly MovieApplicationContext _context;

        public CustomerRepository(MovieApplicationContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetCustomersWithMembershipAsync()
        {
            return await _context.Customer
                .Include(c => c.MembershipType)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Customer> GetCustomerWithDetailsAsync(int id)
        {
            return await _context.Customer
                .Include(c => c.MembershipType)
                .Include(c => c.Movies)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Customer>> GetSubscribedCustomersAsync()
        {
            return await _context.Customer
                .Include(c => c.MembershipType)
                .Where(c => c.IsSubsribed)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Customer>> GetCustomersByMembershipAsync(int membershipTypeId)
        {
            return await _context.Customer
                .Include(c => c.MembershipType)
                .Where(c => c.MembershipTypeId == membershipTypeId)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}
