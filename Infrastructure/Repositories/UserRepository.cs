using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;
using BillingERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly BillingContext _context;

        public UserRepository(BillingContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByUsernameAsync(string userName)
        {
            return await _context.User
                .FirstOrDefaultAsync(u => u.UserName == userName && u.IsActive);
        }

        public async Task<bool> UsernameExistsAsync(string userName)
        {
            return await _context.User
                .AnyAsync(u => u.UserName == userName);
        }

        public async Task<User> CreateAsync(User user)
        {
            _context.User.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
