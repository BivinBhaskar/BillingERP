using BillingERP.Application.DTOs;

namespace BillingERP.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDto>> GetAllAsync();
        Task<CustomerDto?> GetByIdAsync(int id);
        Task<CustomerDto> CreateAsync(CustomerDto customerDto);
        Task<CustomerDto?> UpdateAsync(int id, CustomerDto customerDto);
        Task<bool> DeleteAsync(int customerId);
        //Task<CustomerDto?> GetByMobileAsync(string mobile);
        //Task<bool> ExistsByMobileAsync(string mobile);
        //Task<CustomerDto> CreateQuickAsync(string phone, string name, string? address);
    }
}