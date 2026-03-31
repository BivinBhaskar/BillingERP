using BillingERP.Lib.Dtos;

namespace BillingERP.BL.Services
{
    public interface IVendorService
    {
        Task<IEnumerable<VendorDto>> GetAllAsync();
        Task<VendorDto?> GetByIdAsync(long id);
        Task<VendorDto> CreateAsync(VendorDto vednorDto);
        Task<VendorDto?> UpdateAsync(long id, VendorDto vendorDto);
        Task<bool> DeleteAsync(long vendorId);
    }
}