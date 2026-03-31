using BillingERP.DL.Data;
using BillingERP.Lib.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{
    public class UserService : IUserService
    {
        private readonly BillingContext _context;
        private readonly PasswordHasher<User> _hasher;

        public UserService(BillingContext context)
        {
            _context = context;
            _hasher = new PasswordHasher<User>();
        }

        public async Task<User?> AuthenticateAsync(string userName, string password)
        {
            var user = await _context.User.FirstOrDefaultAsync(u => u.UserName == userName && u.IsActive);
            if (user == null) return null;

            var result = _hasher.VerifyHashedPassword(user, user.Password, password);
            if (result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded)
                return user;

            return null;
        }

        public async Task<User> CreateAsync(User user, string password)
        {
            if (await _context.User.AnyAsync(u => u.UserName == user.UserName))
                throw new InvalidOperationException("Username already exists.");

            user.Password = _hasher.HashPassword(user, password);
            user.CreatedDate = DateTime.UtcNow;
            _context.User.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetByUsernameAsync(string userName)
            => await _context.User.FirstOrDefaultAsync(u => u.UserName == userName);
    }
}