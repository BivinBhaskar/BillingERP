using BillingERP.Lib.Models;

namespace BillingERP.BL.Services
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string userName, string password);
        Task<User> CreateAsync(User user, string password);
        Task<User?> GetByUsernameAsync(string userName);
    }
}