using AutoMapper;
using BillingERP.DL.Data;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{
    public class AccountService : IAccountService
    {
        private readonly BillingContext _context;
        private readonly PasswordHasher<User> _hasher;
        private readonly IMapper _mapper;

        public AccountService(BillingContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            _hasher = new PasswordHasher<User>();
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _context.User
                .Where(u => u.IsActive)
                .OrderBy(u => u.UserName)
                .ToListAsync();

            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _context.User
                .Where(u => u.IsActive)
                .FirstOrDefaultAsync(u => u.UserID == id);

            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> CreateAsync(UserDto userDto)
        {
            var user = _mapper.Map<User>(userDto);

            if (!string.IsNullOrEmpty(userDto.Password))
                user.Password = _hasher.HashPassword(user, userDto.Password);

            user.CreatedDate = DateTime.UtcNow;

            _context.User.Add(user);
            await _context.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto?> UpdateAsync(int id, UserDto userDto)
        {
            var user = await _context.User.FindAsync(id);
            if (user == null) return null;

            _mapper.Map(userDto, user);

            if (!string.IsNullOrEmpty(userDto.Password))
                user.Password = _hasher.HashPassword(user, userDto.Password);

            await _context.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.User.FindAsync(id);
            if (user == null) return false;

            user.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

