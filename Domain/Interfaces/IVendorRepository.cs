using BillingERP.Domain.Entities;

namespace BillingERP.Domain.Interfaces
{
    public interface IVendorRepository
    {
        Task<IEnumerable<Vendor>> GetAllAsync();
        Task<Vendor?> GetByIdAsync(long id);
        Task<Vendor> CreateAsync(Vendor vendor);
        Task<Vendor?> UpdateAsync(Vendor vendor);
        Task<bool> DeleteAsync(long id);
    }
}