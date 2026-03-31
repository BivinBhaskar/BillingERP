using BillingERP.Domain.Entities;

namespace BillingERP.Domain.Interfaces
{
    public interface IAccountRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User> CreateAsync(User user);
        Task<User?> UpdateAsync(User user);
        Task<bool> SoftDeleteAsync(int id);
    }
}