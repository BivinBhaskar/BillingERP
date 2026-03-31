using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;
using BillingERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly BillingContext _context;

        public CustomerRepository(BillingContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customer
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customer
                .FirstOrDefaultAsync(x => x.CustomerId == id);
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            _context.Customer.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer?> UpdateAsync(Customer customer)
        {
            var existing = await _context.Customer.FindAsync(customer.CustomerId);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(customer);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Customer.FindAsync(id);
            if (entity == null) return false;

            _context.Customer.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}