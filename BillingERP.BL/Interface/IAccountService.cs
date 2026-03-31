using BillingERP.Lib.Dtos;

namespace BillingERP.BL.Services
{
    public interface IAccountService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task<UserDto> CreateAsync(UserDto userDto);
        Task<UserDto?> UpdateAsync(int id, UserDto userDto);
        Task<bool> DeleteAsync(int id);
    }
}