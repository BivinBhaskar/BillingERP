using BillingERP.Domain.Entities;

namespace BillingERP.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string userName);
        Task<bool> UsernameExistsAsync(string userName);
        Task<User> CreateAsync(User user);
    }
}
