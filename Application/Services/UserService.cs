using BillingERP.Application.Interfaces;
using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BillingERP.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly PasswordHasher<User> _hasher;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
            _hasher = new PasswordHasher<User>();
        }

        public async Task<User?> AuthenticateAsync(string userName, string password)
        {
            var user = await _repository.GetByUsernameAsync(userName);
            if (user == null) return null;

            var result = _hasher.VerifyHashedPassword(user, user.Password, password);

            return result == PasswordVerificationResult.Success ||
                   result == PasswordVerificationResult.SuccessRehashNeeded
                   ? user
                   : null;
        }

        public async Task<User> CreateAsync(User user, string password)
        {
            if (await _repository.UsernameExistsAsync(user.UserName))
                throw new InvalidOperationException("Username already exists.");

            user.Password = _hasher.HashPassword(user, password);
            user.CreatedDate = DateTime.UtcNow;

            return await _repository.CreateAsync(user);
        }

        public Task<User?> GetByUsernameAsync(string userName)
            => _repository.GetByUsernameAsync(userName);
    }
}