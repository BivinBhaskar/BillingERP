using BillingERP.Lib.Dtos;

namespace BillingERP.BL.Services
{
    public interface IProductConversionService
    {
        Task<bool> CreateAsync(ProductConversionDto dto);
    }
}
