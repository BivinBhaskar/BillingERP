using BillingERP.Domain.Entities;
using BillingERP.Domain.Enums;

namespace BillingERP.Domain.Interfaces
{
    public interface IProductConversionRepository
    {
        Task<bool> ConvertAsync(
            int fromProductId,
            ProductSize fromSize,
            decimal fromQty,
            int toProductId,
            ProductSize toSize,
            decimal toQty,
            decimal conversionCost,
            decimal toPurchasePrice,
            decimal salePrice,
            DateTime conversionDate
        );
    }
}