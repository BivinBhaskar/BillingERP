using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Application.Interfaces;
using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BillingERP.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _repository;
        private readonly PasswordHasher<User> _hasher;
        private readonly IMapper _mapper;

        public AccountService(
            IAccountRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
            _hasher = new PasswordHasher<User>();
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> CreateAsync(UserDto dto)
        {
            var user = _mapper.Map<User>(dto);

            if (!string.IsNullOrEmpty(dto.Password))
                user.Password = _hasher.HashPassword(user, dto.Password);

            user.CreatedDate = DateTime.UtcNow;

            var created = await _repository.CreateAsync(user);

            return _mapper.Map<UserDto>(created);
        }

        public async Task<UserDto?> UpdateAsync(int id, UserDto dto)
        {
            var user = _mapper.Map<User>(dto);
            user.UserID = id;

            if (!string.IsNullOrEmpty(dto.Password))
                user.Password = _hasher.HashPassword(user, dto.Password);

            var updated = await _repository.UpdateAsync(user);

            return updated == null ? null : _mapper.Map<UserDto>(updated);
        }

        public Task<bool> DeleteAsync(int id)
            => _repository.SoftDeleteAsync(id);
    }
}